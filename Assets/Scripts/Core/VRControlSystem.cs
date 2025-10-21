using UnityEngine;
using UnityEngine.UI;

namespace AgroVR
{
    /// <summary>
    /// AgroVR 2.0 - Interactive VR Control System
    /// Allows users to control weather, irrigation, and observe simulation
    /// SDG Alignment: Educational tool (SDG 4), Interactive learning
    /// </summary>
    public class VRControlSystem : MonoBehaviour
    {
        [Header("References")]
        public GPUCropGrowthManager cropManager;
        public GPUSoilMoistureSystem soilSystem;
        public GPUWeatherSystem weatherSystem;
        
        [Header("VR Controllers")]
        public Transform leftController;
        public Transform rightController;
        
        [Header("Interaction")]
        public float wateringRadius = 2f;
        public float wateringAmount = 0.1f;
        public LayerMask interactionLayer;
        
        [Header("UI Panels")]
        public GameObject controlPanel;
        public Slider sunlightSlider;
        public Slider temperatureSlider;
        public Slider timeScaleSlider;
        public Button clearWeatherButton;
        public Button lightRainButton;
        public Button heavyRainButton;
        
        private bool isWatering = false;
        private bool isApplyingFertilizer = false;
        
        void Start()
        {
            // Find systems if not assigned
            if (cropManager == null)
                cropManager = FindObjectOfType<GPUCropGrowthManager>();
            if (soilSystem == null)
                soilSystem = FindObjectOfType<GPUSoilMoistureSystem>();
            if (weatherSystem == null)
                weatherSystem = FindObjectOfType<GPUWeatherSystem>();
            
            SetupUI();
        }
        
        void SetupUI()
        {
            if (sunlightSlider != null)
            {
                sunlightSlider.value = cropManager != null ? cropManager.globalSunlight : 0.8f;
                sunlightSlider.onValueChanged.AddListener(OnSunlightChanged);
            }
            
            if (temperatureSlider != null)
            {
                temperatureSlider.value = cropManager != null ? cropManager.globalTemperature : 25f;
                temperatureSlider.onValueChanged.AddListener(OnTemperatureChanged);
            }
            
            if (timeScaleSlider != null)
            {
                timeScaleSlider.value = cropManager != null ? cropManager.timeScale : 1f;
                timeScaleSlider.onValueChanged.AddListener(OnTimeScaleChanged);
            }
            
            if (clearWeatherButton != null)
                clearWeatherButton.onClick.AddListener(() => SetWeather(GPUWeatherSystem.WeatherType.Clear));
            
            if (lightRainButton != null)
                lightRainButton.onClick.AddListener(() => SetWeather(GPUWeatherSystem.WeatherType.LightRain));
            
            if (heavyRainButton != null)
                heavyRainButton.onClick.AddListener(() => SetWeather(GPUWeatherSystem.WeatherType.HeavyRain));
        }
        
        void Update()
        {
            HandleVRInput();
            UpdateControlPanel();
        }
        
        void HandleVRInput()
        {
            // VR Controller Input (Disabled - requires Oculus Integration package)
            // To enable VR: Install Oculus Integration from Asset Store
            // Then uncomment the code below:
            
            /*
            // Right trigger = Water crops
            if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch))
            {
                if (!isWatering)
                {
                    isWatering = true;
                    StartWatering(rightController.position);
                }
            }
            else
            {
                isWatering = false;
            }
            
            // Left trigger = Apply fertilizer
            if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
            {
                if (!isApplyingFertilizer)
                {
                    isApplyingFertilizer = true;
                    ApplyFertilizer(leftController.position);
                }
            }
            else
            {
                isApplyingFertilizer = false;
            }
            */
            
            // Keyboard controls for testing (works without VR)
            if (Input.GetKey(KeyCode.W))
            {
                Vector3 rayOrigin = Camera.main.transform.position;
                Vector3 rayDirection = Camera.main.transform.forward;
                
                if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 100f))
                {
                    StartWatering(hit.point);
                }
            }
            
            if (Input.GetKey(KeyCode.F))
            {
                Vector3 rayOrigin = Camera.main.transform.position;
                Vector3 rayDirection = Camera.main.transform.forward;
                
                if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 100f))
                {
                    ApplyFertilizer(hit.point);
                }
            }
        }
        
        void StartWatering(Vector3 position)
        {
            if (soilSystem != null)
            {
                soilSystem.AddWaterAtPosition(position, wateringRadius, wateringAmount * Time.deltaTime);
                
                // Visual feedback (could add particle effects here)
                Debug.DrawLine(position, position + Vector3.up * 2f, Color.blue, 0.1f);
            }
        }
        
        void ApplyFertilizer(Vector3 position)
        {
            if (cropManager != null)
            {
                cropManager.AddFertilizer(position, wateringRadius, 0.1f);
                
                // Visual feedback
                Debug.DrawLine(position, position + Vector3.up * 2f, Color.green, 0.1f);
            }
        }
        
        void UpdateControlPanel()
        {
            if (controlPanel == null) return;
            
            // Make panel face the user
            if (Camera.main != null)
            {
                Vector3 targetPosition = Camera.main.transform.position;
                targetPosition.y = controlPanel.transform.position.y;
                controlPanel.transform.LookAt(targetPosition);
                controlPanel.transform.Rotate(0, 180, 0);
            }
        }
        
        void OnSunlightChanged(float value)
        {
            if (cropManager != null)
                cropManager.globalSunlight = value;
        }
        
        void OnTemperatureChanged(float value)
        {
            if (cropManager != null)
                cropManager.globalTemperature = value;
        }
        
        void OnTimeScaleChanged(float value)
        {
            if (cropManager != null)
                cropManager.timeScale = value;
        }
        
        void SetWeather(GPUWeatherSystem.WeatherType weather)
        {
            if (weatherSystem != null)
                weatherSystem.SetWeather(weather);
        }
        
        // Public API for UI buttons
        public void IncreaseTime()
        {
            if (cropManager != null)
                cropManager.timeScale = Mathf.Min(cropManager.timeScale * 2f, 100f);
        }
        
        public void DecreaseTime()
        {
            if (cropManager != null)
                cropManager.timeScale = Mathf.Max(cropManager.timeScale * 0.5f, 0.1f);
        }
        
        public void ResetSimulation()
        {
            // Reload scene or reset systems
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}
