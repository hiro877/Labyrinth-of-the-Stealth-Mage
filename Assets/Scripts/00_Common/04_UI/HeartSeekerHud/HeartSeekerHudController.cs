using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Graphic))]
public class HeartSeekerHudController : MonoBehaviour
{
    private const int MaxEnemySignals = 8;

    private static readonly int EnemyDirectionAngleId = Shader.PropertyToID("_EnemyDirectionAngle");
    private static readonly int EnemySignalCountId = Shader.PropertyToID("_EnemySignalCount");
    private static readonly int EnemyAnglesId = Shader.PropertyToID("_EnemyAngles");
    private static readonly int EnemySignalsId = Shader.PropertyToID("_EnemySignals");
    private static readonly int Distance01Id = Shader.PropertyToID("_Distance01");
    private static readonly int DetectionStrengthId = Shader.PropertyToID("_DetectionStrength");
    private static readonly int PulseStrengthId = Shader.PropertyToID("_PulseStrength");

    [Header("References")]
    [SerializeField] private Material sourceMaterial;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private List<Transform> enemyTargets = new List<Transform>();

    [Header("Auto Tracking")]
    [SerializeField] private bool autoTrackNearestEnemy = true;
    [SerializeField] private string[] enemyTags = { "Enemies", "HiddenEnemies", "EnemyB" };
    [SerializeField] private float refreshTargetsInterval = 1f;
    [SerializeField] private float maxDetectionDistance = 8f;
    [SerializeField] private float minDetectionDistance = 0.5f;
    [SerializeField] private float angleOffsetDegrees = 0f;
    [SerializeField] private bool respectFloorLevel = true;
    [SerializeField] private bool hideWhenNoEnemy = false;
    [SerializeField] private bool showOnlyWhilePlayerChased = false;
    [SerializeField] private bool showOnlyWhileEnemyBgmPlaying = false;

    [Header("Signal")]
    [Range(1, MaxEnemySignals)]
    [SerializeField] private int maxTrackedEnemies = MaxEnemySignals;
    [Range(0f, 2f)]
    [SerializeField] private float pulseStrength = 1.1f;
    [Range(0f, 1f)]
    [SerializeField] private float detectionMultiplier = 1f;
    [SerializeField] private float signalSmoothing = 12f;

    private Graphic graphic;
    private Material runtimeMaterial;
    private float currentDirectionAngle = 90f;
    private float currentDistance01 = 1f;
    private float currentDetectionStrength = 0f;
    private float targetDirectionAngle = 90f;
    private float targetDistance01 = 1f;
    private float targetDetectionStrength = 0f;
    private float nextRefreshTargetsTime;
    private int targetSignalCount;
    private int currentSignalCount;
    private readonly float[] targetAngles = new float[MaxEnemySignals];
    private readonly float[] targetSignals = new float[MaxEnemySignals];
    private readonly float[] currentAngles = new float[MaxEnemySignals];
    private readonly float[] currentSignals = new float[MaxEnemySignals];
    private readonly List<EnemySignal> enemySignals = new List<EnemySignal>(MaxEnemySignals);

    private void Awake()
    {
        graphic = GetComponent<Graphic>();
        SetupMaterial();

        if (playerTransform == null)
        {
            PlayerController playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
            {
                playerTransform = playerController.transform;
            }
        }
    }

    private void OnEnable()
    {
        SetupMaterial();
        RefreshEnemyTargets();
        if (!ShouldShowByChaseState())
        {
            ClearDetectionTargets();
            SetHudVisible(false);
        }
        ApplyMaterialValues(1f);
    }

    private void Update()
    {
        if (runtimeMaterial == null)
        {
            SetupMaterial();
        }

        if (!ShouldShowByChaseState())
        {
            ClearDetectionTargets();
            SetHudVisible(false);
            float hiddenLerpRate = 1f - Mathf.Exp(-signalSmoothing * Time.unscaledDeltaTime);
            ApplyMaterialValues(hiddenLerpRate);
            return;
        }

        if (!hideWhenNoEnemy)
        {
            SetHudVisible(true);
        }

        if (autoTrackNearestEnemy)
        {
            if (Time.unscaledTime >= nextRefreshTargetsTime)
            {
                RefreshEnemyTargets();
            }

            UpdateFromNearbyEnemies();
        }

        float lerpRate = 1f - Mathf.Exp(-signalSmoothing * Time.unscaledDeltaTime);
        ApplyMaterialValues(lerpRate);
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }

    public void SetDetection(float enemyDirectionAngle, float distance, float detectionStrength)
    {
        targetDirectionAngle = NormalizeAngle(enemyDirectionAngle);
        targetDistance01 = Mathf.Clamp01(Mathf.InverseLerp(minDetectionDistance, maxDetectionDistance, distance));
        targetDetectionStrength = Mathf.Clamp01(detectionStrength * detectionMultiplier);
    }

    public void SetDetectionNormalized(float enemyDirectionAngle, float distance01, float detectionStrength)
    {
        targetDirectionAngle = NormalizeAngle(enemyDirectionAngle);
        targetDistance01 = Mathf.Clamp01(distance01);
        targetDetectionStrength = Mathf.Clamp01(detectionStrength * detectionMultiplier);
        SetSignalTarget(0, targetDirectionAngle, targetDetectionStrength * DistanceToSignalFactor(targetDistance01));
        targetSignalCount = targetDetectionStrength > 0f ? 1 : 0;
        ClearUnusedSignalTargets(targetSignalCount);
    }

    public void SetDetectionSignals(IList<float> enemyDirectionAngles, IList<float> distance01s, IList<float> detectionStrengths)
    {
        int count = Mathf.Min(maxTrackedEnemies, MaxEnemySignals);
        count = Mathf.Min(count, enemyDirectionAngles != null ? enemyDirectionAngles.Count : 0);
        count = Mathf.Min(count, distance01s != null ? distance01s.Count : 0);
        count = Mathf.Min(count, detectionStrengths != null ? detectionStrengths.Count : 0);

        targetSignalCount = count;
        targetDetectionStrength = 0f;
        targetDistance01 = 1f;

        for (int i = 0; i < count; i++)
        {
            float distance01 = Mathf.Clamp01(distance01s[i]);
            float detectionStrength = Mathf.Clamp01(detectionStrengths[i] * detectionMultiplier);
            float signal = detectionStrength * DistanceToSignalFactor(distance01);
            SetSignalTarget(i, enemyDirectionAngles[i], signal);

            if (signal > targetDetectionStrength)
            {
                targetDirectionAngle = NormalizeAngle(enemyDirectionAngles[i]);
                targetDistance01 = distance01;
                targetDetectionStrength = signal;
            }
        }

        ClearUnusedSignalTargets(count);
    }

    public void SetPulseStrength(float value)
    {
        pulseStrength = Mathf.Clamp(value, 0f, 2f);
    }

    public void SetTargets(Transform player, IEnumerable<Transform> enemies)
    {
        playerTransform = player;
        enemyTargets.Clear();

        if (enemies == null)
        {
            return;
        }

        foreach (Transform enemy in enemies)
        {
            if (enemy != null)
            {
                enemyTargets.Add(enemy);
            }
        }
    }

    private void SetupMaterial()
    {
        if (graphic == null)
        {
            graphic = GetComponent<Graphic>();
        }

        if (runtimeMaterial != null)
        {
            graphic.material = runtimeMaterial;
            return;
        }

        Material baseMaterial = sourceMaterial;
        if (baseMaterial == null && graphic.material != null)
        {
            baseMaterial = graphic.material;
        }

        if (baseMaterial == null || baseMaterial.shader == null || baseMaterial.shader.name == "UI/Default")
        {
            Shader shader = Shader.Find("Labyrinth/UI/Heart Seeker HUD");
            if (shader != null)
            {
                baseMaterial = new Material(shader);
            }
        }

        if (baseMaterial == null)
        {
            Debug.LogError("HeartSeekerHudController: Heart Seeker HUD shader/material was not found.", this);
            return;
        }

        runtimeMaterial = new Material(baseMaterial)
        {
            name = $"{baseMaterial.name} (Runtime)"
        };

        graphic.material = runtimeMaterial;
        graphic.raycastTarget = false;
    }

    private void RefreshEnemyTargets()
    {
        nextRefreshTargetsTime = Time.unscaledTime + Mathf.Max(0.1f, refreshTargetsInterval);
        enemyTargets.RemoveAll(enemy => enemy == null);

        foreach (string enemyTag in enemyTags)
        {
            if (string.IsNullOrWhiteSpace(enemyTag))
            {
                continue;
            }

            GameObject[] taggedEnemies;
            try
            {
                taggedEnemies = GameObject.FindGameObjectsWithTag(enemyTag);
            }
            catch (UnityException)
            {
                continue;
            }

            foreach (GameObject enemyObject in taggedEnemies)
            {
                if (enemyObject != null && !enemyTargets.Contains(enemyObject.transform))
                {
                    enemyTargets.Add(enemyObject.transform);
                }
            }
        }
    }

    private void UpdateFromNearbyEnemies()
    {
        if (playerTransform == null)
        {
            ClearDetectionTargets();
            return;
        }

        enemySignals.Clear();
        Vector3 playerPosition = playerTransform.position;

        for (int i = enemyTargets.Count - 1; i >= 0; i--)
        {
            Transform enemy = enemyTargets[i];
            if (enemy == null)
            {
                enemyTargets.RemoveAt(i);
                continue;
            }

            if (!IsTargetOnCurrentFloor(enemy))
            {
                continue;
            }

            float distance = Vector2.Distance(playerPosition, enemy.position);
            if (distance > maxDetectionDistance)
            {
                continue;
            }

            Vector2 direction = enemy.position - playerPosition;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + angleOffsetDegrees;
            float distance01 = Mathf.Clamp01(Mathf.InverseLerp(minDetectionDistance, maxDetectionDistance, distance));
            float signal = Mathf.Clamp01((1f - distance01) * detectionMultiplier);
            enemySignals.Add(new EnemySignal(NormalizeAngle(angle), distance01, signal));
        }

        if (enemySignals.Count == 0)
        {
            ClearDetectionTargets();
            if (hideWhenNoEnemy)
            {
                SetHudVisible(false);
            }
            return;
        }

        if (hideWhenNoEnemy)
        {
            SetHudVisible(true);
        }

        enemySignals.Sort((a, b) => b.Signal.CompareTo(a.Signal));

        targetSignalCount = Mathf.Min(enemySignals.Count, Mathf.Min(maxTrackedEnemies, MaxEnemySignals));
        for (int i = 0; i < targetSignalCount; i++)
        {
            EnemySignal signal = enemySignals[i];
            SetSignalTarget(i, signal.Angle, signal.Signal);
        }

        EnemySignal strongestSignal = enemySignals[0];
        targetDirectionAngle = strongestSignal.Angle;
        targetDistance01 = strongestSignal.Distance01;
        targetDetectionStrength = strongestSignal.Signal;
        ClearUnusedSignalTargets(targetSignalCount);
    }

    private void ApplyMaterialValues(float lerpRate)
    {
        if (runtimeMaterial == null)
        {
            return;
        }

        currentDirectionAngle = Mathf.LerpAngle(currentDirectionAngle, targetDirectionAngle, lerpRate);
        currentDistance01 = Mathf.Lerp(currentDistance01, targetDistance01, lerpRate);
        currentDetectionStrength = Mathf.Lerp(currentDetectionStrength, targetDetectionStrength, lerpRate);
        currentSignalCount = targetSignalCount;

        for (int i = 0; i < MaxEnemySignals; i++)
        {
            currentAngles[i] = Mathf.LerpAngle(currentAngles[i], targetAngles[i], lerpRate);
            currentSignals[i] = Mathf.Lerp(currentSignals[i], targetSignals[i], lerpRate);
        }

        runtimeMaterial.SetFloat(EnemyDirectionAngleId, currentDirectionAngle);
        runtimeMaterial.SetFloat(EnemySignalCountId, currentSignalCount);
        runtimeMaterial.SetFloatArray(EnemyAnglesId, currentAngles);
        runtimeMaterial.SetFloatArray(EnemySignalsId, currentSignals);
        runtimeMaterial.SetFloat(Distance01Id, currentDistance01);
        runtimeMaterial.SetFloat(DetectionStrengthId, currentDetectionStrength);
        runtimeMaterial.SetFloat(PulseStrengthId, pulseStrength);
    }

    private bool IsTargetOnCurrentFloor(Transform enemy)
    {
        if (!respectFloorLevel || MainGameScene.instance == null)
        {
            return true;
        }

        Enemy1Controller enemy1Controller = enemy.GetComponent<Enemy1Controller>();
        if (enemy1Controller == null)
        {
            return true;
        }

        return enemy1Controller.GetFixedFloor() == MainGameScene.instance.GetPlayerFloor();
    }

    private void SetSignalTarget(int index, float angle, float signal)
    {
        if (index < 0 || index >= MaxEnemySignals)
        {
            return;
        }

        targetAngles[index] = NormalizeAngle(angle);
        targetSignals[index] = Mathf.Clamp01(signal);
    }

    private void ClearUnusedSignalTargets(int startIndex)
    {
        for (int i = Mathf.Clamp(startIndex, 0, MaxEnemySignals); i < MaxEnemySignals; i++)
        {
            targetSignals[i] = 0f;
        }
    }

    private void ClearDetectionTargets()
    {
        targetDistance01 = 1f;
        targetDetectionStrength = 0f;
        targetSignalCount = 0;
        ClearUnusedSignalTargets(0);
    }

    private bool ShouldShowByChaseState()
    {
        if(MainGameScene.instance == null)
        {
            return !showOnlyWhilePlayerChased && !showOnlyWhileEnemyBgmPlaying;
        }

        if(showOnlyWhileEnemyBgmPlaying)
        {
            return MainGameScene.instance.IsBgmPlaying(AudioManager.BgmStateId.EnemyIsActive);
        }

        return !showOnlyWhilePlayerChased || MainGameScene.instance.IsPlayerBeingChased();
    }

    private void SetHudVisible(bool visible)
    {
        if (graphic != null)
        {
            graphic.enabled = visible;
        }
    }

    private float DistanceToSignalFactor(float distance01)
    {
        return Mathf.Lerp(1f, 1f - Mathf.Clamp01(distance01), 0.55f);
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f)
        {
            angle += 360f;
        }

        return angle;
    }

    private readonly struct EnemySignal
    {
        public readonly float Angle;
        public readonly float Distance01;
        public readonly float Signal;

        public EnemySignal(float angle, float distance01, float signal)
        {
            Angle = angle;
            Distance01 = distance01;
            Signal = signal;
        }
    }
}
