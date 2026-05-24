Shader "Labyrinth/UI/Heart Seeker HUD"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _RingColor ("Ring Color", Color) = (0.42, 0.96, 1.0, 0.82)
        _EnemyColor ("Enemy Direction Color", Color) = (1.0, 0.32, 0.18, 1.0)

        _Radius ("Radius", Range(0.1, 0.49)) = 0.34
        _Thickness ("Thickness", Range(0.005, 0.2)) = 0.035
        _Softness ("Edge Softness", Range(0.001, 0.08)) = 0.015

        _WaveAmplitude ("Base Wave Amplitude", Range(0, 0.08)) = 0.012
        _EnemyWaveAmplitude ("Enemy Wave Amplitude", Range(0, 0.3)) = 0.16
        _EnemyNeighborWaveAmplitude ("Enemy Neighbor Wave Amplitude", Range(0, 0.16)) = 0.045
        _WaveFrequency ("Wave Frequency", Range(1, 64)) = 18
        _WaveSpeed ("Wave Speed", Range(0, 12)) = 3

        _EnemyDirectionAngle ("Enemy Direction Angle", Float) = 90
        _EnemyAngularWidth ("Enemy Angular Width", Range(1, 180)) = 18
        _EnemySpikeSharpness ("Enemy Spike Sharpness", Range(1, 16)) = 6
        _PulseStrength ("Pulse Strength", Range(0, 2)) = 0.7
        _PulseRate ("Pulse Rate", Range(0.1, 8)) = 1.4
        _DetectionStrength ("Detection Strength", Range(0, 1)) = 0
        _Distance01 ("Distance 01", Range(0, 1)) = 1
        _DistanceFade ("Distance Fade", Range(0, 1)) = 0.55

        _InnerGlow ("Inner Glow", Range(0, 1)) = 0.32
        _OuterGlow ("Outer Glow", Range(0, 1)) = 0.22

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "HeartSeekerHud"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float _EnemySignalCount;
            float _EnemyAngles[8];
            float _EnemySignals[8];

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _RingColor;
                float4 _EnemyColor;
                float _Radius;
                float _Thickness;
                float _Softness;
                float _WaveAmplitude;
                float _EnemyWaveAmplitude;
                float _EnemyNeighborWaveAmplitude;
                float _WaveFrequency;
                float _WaveSpeed;
                float _EnemyDirectionAngle;
                float _EnemyAngularWidth;
                float _EnemySpikeSharpness;
                float _PulseStrength;
                float _PulseRate;
                float _DetectionStrength;
                float _Distance01;
                float _DistanceFade;
                float _InnerGlow;
                float _OuterGlow;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }

            float AngleDistance(float a, float b)
            {
                float delta = a - b;
                return abs(atan2(sin(delta), cos(delta)));
            }

            float RingMask(float distanceFromRing, float halfThickness, float softness)
            {
                return 1.0 - smoothstep(halfThickness, halfThickness + softness, distanceFromRing);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 centeredUv = input.uv * 2.0 - 1.0;
                float radius = length(centeredUv) * 0.5;
                float angle = atan2(centeredUv.y, centeredUv.x);

                float timeValue = _Time.y;
                float baseWave =
                    sin(angle * _WaveFrequency + timeValue * _WaveSpeed) * 0.65 +
                    sin(angle * (_WaveFrequency * 0.47) - timeValue * (_WaveSpeed * 1.37)) * 0.35;

                float pulse = pow(saturate(sin(timeValue * _PulseRate * 6.2831853) * 0.5 + 0.5), 3.0);
                float angularWidth = max(radians(_EnemyAngularWidth), 0.001);
                float distanceFactor = lerp(1.0, 1.0 - saturate(_Distance01), _DistanceFade);
                float fallbackAngle = radians(_EnemyDirectionAngle);
                float fallbackDirection = 1.0 - smoothstep(0.0, angularWidth, AngleDistance(angle, fallbackAngle));
                fallbackDirection = pow(saturate(fallbackDirection), _EnemySpikeSharpness);
                float enemySignal = fallbackDirection * saturate(_DetectionStrength) * distanceFactor;
                float neighborAngularWidth = angularWidth * 2.8;
                float fallbackNeighborDirection = 1.0 - smoothstep(0.0, neighborAngularWidth, AngleDistance(angle, fallbackAngle));
                fallbackNeighborDirection = pow(saturate(fallbackNeighborDirection), 1.65);
                float enemyNeighborSignal = fallbackNeighborDirection * saturate(_DetectionStrength) * distanceFactor;

                [unroll]
                for (int i = 0; i < 8; i++)
                {
                    float isActive = step(i + 0.5, _EnemySignalCount);
                    float enemyAngle = radians(_EnemyAngles[i]);
                    float enemyDirection = 1.0 - smoothstep(0.0, angularWidth, AngleDistance(angle, enemyAngle));
                    enemyDirection = pow(saturate(enemyDirection), _EnemySpikeSharpness);
                    enemySignal = max(enemySignal, enemyDirection * saturate(_EnemySignals[i]) * isActive);

                    float neighborDirection = 1.0 - smoothstep(0.0, neighborAngularWidth, AngleDistance(angle, enemyAngle));
                    neighborDirection = pow(saturate(neighborDirection), 1.65);
                    enemyNeighborSignal = max(enemyNeighborSignal, neighborDirection * saturate(_EnemySignals[i]) * isActive);
                }
                float heartbeat = (0.32 + pulse * 1.35) * _PulseStrength;

                float waveOffset = _WaveAmplitude * baseWave * (1.0 + pulse * _PulseStrength * 0.35);
                waveOffset += _EnemyNeighborWaveAmplitude * enemyNeighborSignal * heartbeat * baseWave;
                waveOffset += _EnemyWaveAmplitude * enemySignal * heartbeat * (1.0 + pulse * 0.75);

                float targetRadius = _Radius + waveOffset;
                float distanceFromRing = abs(radius - targetRadius);
                float ring = RingMask(distanceFromRing, _Thickness * 0.5, _Softness);

                float innerGlow = 1.0 - smoothstep(_Thickness * 0.8, _Thickness * 4.0, abs(radius - targetRadius));
                float outerGlow = 1.0 - smoothstep(_Thickness * 1.2, _Thickness * 6.0, abs(radius - targetRadius));

                float4 color = lerp(_RingColor, _EnemyColor, saturate(enemySignal * 1.25));
                float alpha = ring * color.a;
                alpha += innerGlow * _InnerGlow * color.a * 0.45;
                alpha += outerGlow * _OuterGlow * color.a * enemySignal;
                alpha *= input.color.a;

                color.rgb *= input.color.rgb;
                color.a = saturate(alpha);
                return half4(color.rgb, color.a);
            }
            ENDHLSL
        }
    }
}
