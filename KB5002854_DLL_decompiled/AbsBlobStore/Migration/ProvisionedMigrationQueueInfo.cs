namespace AbsBlobStore.Migration;

public class ProvisionedMigrationQueueInfo
{
	public ResourceSaSInfo JobQueue { get; set; }

	public ProvisionedMigrationQueueInfo()
	{
	}

	public ProvisionedMigrationQueueInfo(ResourceSaSInfo jobQueue)
	{
		JobQueue = jobQueue;
	}
}
