using TMPro;
using UnityEngine;

public class BaseSpawnerView<T> : MonoBehaviour where T : PoolableObject
{
    private const string SpawnedLabel = "Заспавнено за всё время";
    private const string CreatedLabel = "Создано объектов";
    private const string ActiveLabel = "Активных на сцене";
    
    [SerializeField] private BaseSpawner<T> _spawner;
    [SerializeField] private TextMeshProUGUI _statsText;

    private void Awake()
    {
        ValidateComponents();
    }
    
    private void Start()
    {
        if (_spawner != null)
        {
            _spawner.StatsChanged += UpdateView;
            UpdateView(_spawner.Statistics);
        }
    }

    private void OnDestroy()
    {
        if (_spawner != null)
        {
            _spawner.StatsChanged -= UpdateView;
        }
    }
    
    private void ValidateComponents()
    {
        if (_spawner == null)
            throw new MissingComponentException($"Spawner is not assigned to {gameObject.name}");

        if (_statsText == null)
            throw new MissingComponentException($"Stats TextMeshProUGUI is not assigned to {gameObject.name}");
    }


    private void UpdateView(SpawnerInfo info)
    {
        if (info == null)
            return;

        _statsText.text = FormatStats(info);
    }

    private string FormatStats(SpawnerInfo info)
    {
        return $"{info.ObjectName}\n" +
               $"{SpawnedLabel}: {info.SpawnedCount}\n" +
               $"{CreatedLabel}: {info.CreatedCount}\n" +
               $"{ActiveLabel}: {info.ActiveCount}";
    }
}
