namespace AzureJobs;

public class AzureJobsStorageAccount
{
	public readonly string Name;

	public readonly string Key;

	public AzureJobsStorageAccount(string name, string key)
	{
		Name = name;
		Key = key;
	}
}
