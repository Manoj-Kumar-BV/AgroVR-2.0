using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace AgroVR
{
    /// <summary>
    /// AgroVR 2.0 - SDG Metrics Dashboard
    /// Tracks and displays SDG-aligned metrics in real-time
    /// SDG Alignment: SDG 2 (Food Security), SDG 6 (Water), SDG 13 (Climate)
    /// </summary>
    public class SDGMetricsDashboard : MonoBehaviour
    {
        [Header("References")]
        public GPUCropGrowthManager cropManager;
        public GPUSoilMoistureSystem soilSystem;
        public GPUWeatherSystem weatherSystem;
        
        [Header("UI Elements")]
        public Text yieldText;
        public Text waterEfficiencyText;
        public Text healthText;
        public Text sdgScoreText;
        public Image sdg2Icon; // Zero Hunger
        public Image sdg6Icon; // Clean Water
        public Image sdg13Icon; // Climate Action
        
        [Header("Data Tracking")]
        public float totalWaterUsed = 0f;
        public float totalYieldGenerated = 0f;
        public int daysSimulated = 0;
        
        [Header("SDG Scores")]
        [Range(0f, 100f)] public float sdg2Score = 0f; // Food Security
        [Range(0f, 100f)] public float sdg6Score = 0f; // Water Efficiency
        [Range(0f, 100f)] public float sdg13Score = 0f; // Climate Resilience
        
        private float updateInterval = 1f;
        private float nextUpdateTime = 0f;
        private List<float> yieldHistory = new List<float>();
        private List<float> waterHistory = new List<float>();
        
        void Start()
        {
            if (cropManager == null)
                cropManager = FindObjectOfType<GPUCropGrowthManager>();
            if (soilSystem == null)
                soilSystem = FindObjectOfType<GPUSoilMoistureSystem>();
            if (weatherSystem == null)
                weatherSystem = FindObjectOfType<GPUWeatherSystem>();
        }
        
        void Update()
        {
            if (Time.time >= nextUpdateTime)
            {
                UpdateMetrics();
                CalculateSDGScores();
                UpdateUI();
                nextUpdateTime = Time.time + updateInterval;
            }
        }
        
        void UpdateMetrics()
        {
            if (cropManager == null) return;
            
            // Track water usage
            float currentWater = cropManager.globalRainfall;
            totalWaterUsed += currentWater * Time.deltaTime;
            waterHistory.Add(currentWater);
            
            // Track yield
            totalYieldGenerated = cropManager.totalYield;
            yieldHistory.Add(totalYieldGenerated);
            
            // Track simulation time
            daysSimulated = Mathf.FloorToInt(cropManager.timeOfDay / 24f);
            
            // Keep history manageable
            if (yieldHistory.Count > 100)
            {
                yieldHistory.RemoveAt(0);
                waterHistory.RemoveAt(0);
            }
        }
        
        void CalculateSDGScores()
        {
            // SDG 2: Zero Hunger (Food Security)
            // Based on total yield and crop health
            float yieldFactor = Mathf.Clamp01(totalYieldGenerated / 1000f); // Target: 1000kg
            float healthFactor = cropManager != null ? cropManager.averageHealth : 0f;
            sdg2Score = (yieldFactor * 0.7f + healthFactor * 0.3f) * 100f;
            
            // SDG 6: Clean Water and Sanitation (Water Efficiency)
            // Based on yield per water used
            float waterEfficiency = totalWaterUsed > 0 ? (totalYieldGenerated / totalWaterUsed) : 0f;
            float efficiencyFactor = Mathf.Clamp01(waterEfficiency / 10f); // Target: 10 kg/L
            sdg6Score = efficiencyFactor * 100f;
            
            // SDG 13: Climate Action (Climate Resilience)
            // Based on crop survival under variable conditions
            float temperatureStress = cropManager != null ? 
                Mathf.Abs(cropManager.globalTemperature - 25f) / 20f : 0f;
            float climateResilience = Mathf.Clamp01(1f - temperatureStress) * healthFactor;
            sdg13Score = climateResilience * 100f;
        }
        
        void UpdateUI()
        {
            if (yieldText != null)
                yieldText.text = $"Total Yield: {totalYieldGenerated:F1} kg";
            
            if (waterEfficiencyText != null)
            {
                float efficiency = cropManager != null ? cropManager.waterEfficiency : 0f;
                waterEfficiencyText.text = $"Water Efficiency: {efficiency:F2} kg/L";
            }
            
            if (healthText != null)
            {
                float health = cropManager != null ? cropManager.averageHealth : 0f;
                healthText.text = $"Crop Health: {health * 100f:F0}%";
            }
            
            if (sdgScoreText != null)
            {
                float overallScore = (sdg2Score + sdg6Score + sdg13Score) / 3f;
                sdgScoreText.text = $"SDG Impact Score: {overallScore:F0}/100";
            }
            
            // Update SDG icons with color coding
            UpdateSDGIcon(sdg2Icon, sdg2Score);
            UpdateSDGIcon(sdg6Icon, sdg6Score);
            UpdateSDGIcon(sdg13Icon, sdg13Score);
        }
        
        void UpdateSDGIcon(Image icon, float score)
        {
            if (icon == null) return;
            
            // Color code based on score
            if (score >= 75f)
                icon.color = Color.green; // Excellent
            else if (score >= 50f)
                icon.color = Color.yellow; // Good
            else if (score >= 25f)
                icon.color = new Color(1f, 0.5f, 0f); // Orange/Fair
            else
                icon.color = Color.red; // Poor
        }
        
        void OnGUI()
        {
            // Fallback UI if Text components not assigned
            GUI.Box(new Rect(Screen.width - 320, 10, 300, 300), "SDG Impact Dashboard");
            
            int y = 40;
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"SDG 2 - Zero Hunger: {sdg2Score:F0}/100"); y += 25;
            DrawProgressBar(Screen.width - 310, y, 280, 15, sdg2Score / 100f, Color.green); y += 25;
            
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"SDG 6 - Clean Water: {sdg6Score:F0}/100"); y += 25;
            DrawProgressBar(Screen.width - 310, y, 280, 15, sdg6Score / 100f, Color.blue); y += 25;
            
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"SDG 13 - Climate Action: {sdg13Score:F0}/100"); y += 25;
            DrawProgressBar(Screen.width - 310, y, 280, 15, sdg13Score / 100f, Color.cyan); y += 35;
            
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"Total Yield: {totalYieldGenerated:F1} kg"); y += 20;
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"Water Used: {totalWaterUsed:F1} L"); y += 20;
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"Days Simulated: {daysSimulated}"); y += 20;
            
            float avgHealth = cropManager != null ? cropManager.averageHealth : 0f;
            GUI.Label(new Rect(Screen.width - 310, y, 280, 20), 
                $"Average Health: {avgHealth * 100f:F0}%"); y += 20;
        }
        
        void DrawProgressBar(float x, float y, float width, float height, float progress, Color color)
        {
            // Background
            GUI.color = Color.gray;
            GUI.Box(new Rect(x, y, width, height), "");
            
            // Progress
            GUI.color = color;
            GUI.Box(new Rect(x, y, width * progress, height), "");
            
            GUI.color = Color.white;
        }
        
        // Export data for research/analysis
        public string ExportMetricsToCSV()
        {
            string csv = "Day,Yield,WaterUsed,SDG2,SDG6,SDG13\n";
            csv += $"{daysSimulated},{totalYieldGenerated},{totalWaterUsed},{sdg2Score},{sdg6Score},{sdg13Score}\n";
            
            return csv;
        }
        
        public void SaveMetricsToFile()
        {
            string data = ExportMetricsToCSV();
            string path = Application.persistentDataPath + "/AgroVR_Metrics.csv";
            System.IO.File.WriteAllText(path, data);
            Debug.Log($"Metrics saved to: {path}");
        }
    }
}
