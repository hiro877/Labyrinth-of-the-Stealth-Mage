# Heart Seeker HUD setup

## Files

- `Assets/Shaders/UI/HeartSeekerHud.shader`
- `Assets/Scripts/00_Common/04_UI/HeartSeekerHud/HeartSeekerHudController.cs`

## Material

1. Use `Assets/Materials/UI/M_HeartSeekerHud.mat`.
2. It uses Shader `Labyrinth/UI/Heart Seeker HUD`.
3. Initial values:
   - Radius: `0.34`
   - Thickness: `0.035`
   - Base Wave Amplitude: `0.012`
   - Enemy Wave Amplitude: `0.06`
   - Enemy Angular Width: `38`
   - Pulse Strength: `0.7`
   - Detection Strength: `0`

## Canvas UI

1. Open `Stage1-1`, `Stage2-1`, and `Stage3-1`.
2. Under the stage `GameCanvas`, create either `UI > Raw Image` or `UI > Image`.
3. Rename it to `HeartSeekerHud`.
4. Set RectTransform to a square, for example `220 x 220`.
5. Place it where the detector should appear.
6. Assign `Assets/Materials/UI/M_HeartSeekerHud.mat` to the Image/RawImage Material.
7. Add `HeartSeekerHudController`.

## Controller

- `Source Material`: assign `M_HeartSeekerHud`.
- `Player Transform`: assign the stage `Player`. If empty, the script finds `PlayerController`.
- `Enemy Targets`: can be assigned manually.
- `Auto Track Nearest Enemy`: when enabled, the script finds objects tagged `Enemies`, `HiddenEnemies`, and `EnemyB`.
- `Max Tracked Enemies`: controls how many enemies can make the ring spike at once. The shader supports up to 8.
- `Max Detection Distance`: distance where signal becomes 0.
- `Min Detection Distance`: distance where signal becomes strongest.
- `Angle Offset Degrees`: use this if UI angle needs rotation. Shader convention is `0 = right`, `90 = up`, `180 = left`, `270 = down`.
- `Respect Floor Level`: ignores `Enemy1Controller` targets that are not on the same floor as the player.

## C# API

If another enemy detection system already calculates the signal, disable `Auto Track Nearest Enemy` and call:

```csharp
heartSeekerHud.SetDetection(enemyDirectionAngle, distance, detectionStrength);
```

or, if the distance is already normalized:

```csharp
heartSeekerHud.SetDetectionNormalized(enemyDirectionAngle, distance01, detectionStrength);
```

`distance01` is `0 = near` and `1 = far`.

For multiple enemies, pass parallel lists. Each index is one enemy direction:

```csharp
heartSeekerHud.SetDetectionSignals(enemyDirectionAngles, distance01s, detectionStrengths);
```
