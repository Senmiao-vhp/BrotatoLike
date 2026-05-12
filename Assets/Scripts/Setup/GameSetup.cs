using UnityEngine;
using UnityEngine.UI;

public class GameSetup : MonoBehaviour
{
    [Header("References")]
    public Canvas canvas;
    public Slider healthSlider;
    public Text healthText;
    public Text expText;
    public GameUI gameUI;
    public EnemySpawner enemySpawner;
    public GameObject enemyPrefab;

    private void Awake()
    {
        ConfigureUI();
        ConfigureSpawner();
        Destroy(gameObject);
    }

    private void ConfigureUI()
    {
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = 100;
            healthSlider.value = 100;
        }

        if (gameUI != null)
        {
            // 使用反射设置私有字段
            System.Reflection.FieldInfo healthSliderField = typeof(GameUI).GetField("healthSlider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (healthSliderField != null) healthSliderField.SetValue(gameUI, healthSlider);

            System.Reflection.FieldInfo healthTextField = typeof(GameUI).GetField("healthText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (healthTextField != null) healthTextField.SetValue(gameUI, healthText);

            System.Reflection.FieldInfo expTextField = typeof(GameUI).GetField("expText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (expTextField != null) expTextField.SetValue(gameUI, expText);
        }
    }

    private void ConfigureSpawner()
    {
        if (enemySpawner != null && enemyPrefab != null)
        {
            System.Reflection.FieldInfo enemyPrefabField = typeof(EnemySpawner).GetField("enemyPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (enemyPrefabField != null) enemyPrefabField.SetValue(enemySpawner, enemyPrefab);
        }
    }
}
