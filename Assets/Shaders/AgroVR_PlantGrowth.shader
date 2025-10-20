// AgroVR 2.0 - Advanced Plant Growth Shader
// Computer Graphics: Vertex animation, wind effects, procedural growth
// Demonstrates: Vertex shader programming, procedural animation

Shader "AgroVR/PlantGrowth"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _GrowthStage ("Growth Stage", Range(0,5)) = 0
        _Health ("Health", Range(0,1)) = 1
        _WindSpeed ("Wind Speed", Float) = 1.0
        _WindStrength ("Wind Strength", Float) = 0.5
        _Wetness ("Wetness", Range(0,1)) = 0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        // Surface shader with custom vertex function
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0
        
        sampler2D _MainTex;
        fixed4 _Color;
        float _GrowthStage;
        float _Health;
        float _WindSpeed;
        float _WindStrength;
        float _Wetness;
        
        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 vertexColor;
        };
        
        // Noise function for wind
        float noise(float3 p)
        {
            return frac(sin(dot(p, float3(12.9898, 78.233, 45.5432))) * 43758.5453);
        }
        
        // Vertex shader - procedural animation
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            
            // Wind animation (affects upper vertices more)
            float heightFactor = v.vertex.y; // Vertices higher up sway more
            float time = _Time.y * _WindSpeed;
            
            // Two-phase wind (different frequencies for natural look)
            float wind1 = sin(time + v.vertex.x * 0.5) * _WindStrength;
            float wind2 = cos(time * 0.7 + v.vertex.z * 0.3) * _WindStrength * 0.5;
            
            // Apply wind offset
            v.vertex.x += (wind1 + wind2) * heightFactor * _GrowthStage / 5.0;
            v.vertex.z += (wind2 - wind1 * 0.5) * heightFactor * _GrowthStage / 5.0;
            
            // Growth animation (scale based on growth stage)
            float growthScale = lerp(0.1, 1.0, _GrowthStage / 5.0);
            v.vertex.xyz *= growthScale;
            
            // Store vertex height for use in surface shader
            o.vertexColor = float3(heightFactor, _GrowthStage, _Health);
        }
        
        // Surface shader
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Base texture
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            
            // Health-based color tinting
            float3 healthyColor = c.rgb;
            float3 unhealthyColor = float3(0.6, 0.4, 0.2); // Brown for unhealthy
            c.rgb = lerp(unhealthyColor, healthyColor, _Health);
            
            // Wetness effect (darker when wet)
            c.rgb = lerp(c.rgb, c.rgb * 0.6, _Wetness);
            
            // Growth stage color variation
            if (_GrowthStage < 1.0)
            {
                // Seedling - lighter green
                c.rgb = lerp(float3(0.8, 0.9, 0.5), c.rgb, _GrowthStage);
            }
            else if (_GrowthStage >= 4.5)
            {
                // Mature - add yellow/golden tint
                c.rgb = lerp(c.rgb, float3(0.9, 0.8, 0.3), (_GrowthStage - 4.5) * 2.0);
            }
            
            o.Albedo = c.rgb;
            o.Alpha = c.a;
            o.Smoothness = lerp(0.2, 0.5, _Wetness);
            o.Metallic = 0;
        }
        ENDCG
    }
    
    FallBack "Diffuse"
}
