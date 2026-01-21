public class SpawnerInfo
{
    public string ObjectName { get; }
    public int SpawnedCount { get; private set; }
    public int CreatedCount { get; private set; }
    public int ActiveCount { get; private set; }

    public SpawnerInfo(string objectName)
    {
        ObjectName = objectName;
    }

    public void IncreaseSpawnedCount()
    {
        SpawnedCount++;
    }

    public void IncreaseCreatedCount()
    {
        CreatedCount++;
    }

    public void UpdateActiveCount(int count)
    {
        ActiveCount = count;
    }
}
