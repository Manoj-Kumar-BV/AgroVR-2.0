// AgroVR 2.0 - Soil Moisture Heatmap Shader
// Computer Graphics: Data visualization, heatmap rendering
// Demonstrates: Fragment shader programming, color grading

Shader "AgroVR/SoilMoistureHeatmap"
{
    Properties
    {
        _MainTex ("Moisture Texture", 2D) = "white" {}
        _Intensity ("Intensity", Range(0,2)) = 1
        _DryColor ("Dry Color", Color) = (0.6, 0.4, 0.2, 1)
        _MoistColor ("Moist Color", Color) = (0.2, 0.8, 0.3, 1)
        _WetColor ("Wet Color", Color) = (0.2, 0.3, 1.0, 1)
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        
        sampler2D _MainTex;
        float _Intensity;
        fixed4 _DryColor;
        fixed4 _MoistColor;
        fixed4 _WetColor;
        
        struct Input
        {
            float2 uv_MainTex;
        };
        
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Sample moisture value from texture
            float moisture = tex2D(_MainTex, IN.uv_MainTex).r;
            
            // Multi-point gradient for heatmap
            fixed4 color;
            
            if (moisture < 0.3)
            {
                // Dry to slightly moist
                color = lerp(_DryColor, _MoistColor, moisture / 0.3);
            }
            else if (moisture < 0.7)
            {
                // Moist to wet
                color = lerp(_MoistColor, _WetColor, (moisture - 0.3) / 0.4);
            }
            else
            {
                // Very wet (saturated)
                color = lerp(_WetColor, fixed4(0.1, 0.2, 0.8, 1), (moisture - 0.7) / 0.3);
            }
            
            // Apply intensity
            color.rgb *= _Intensity;
            
            o.Albedo = color.rgb;
            o.Alpha = color.a;
            o.Smoothness = lerp(0.1, 0.6, moisture);
            o.Metallic = 0;
        }
        ENDCG
    }
    
    FallBack "Diffuse"
}
