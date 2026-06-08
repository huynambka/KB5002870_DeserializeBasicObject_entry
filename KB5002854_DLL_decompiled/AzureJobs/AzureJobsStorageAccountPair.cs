namespace AzureJobs;

public class AzureJobsStorageAccountPair
{
	public readonly AzureJobsStorageAccount PrimaryAccount;

	public readonly AzureJobsStorageAccount DrAccount;

	public AzureJobsStorageAccountPair(AzureJobsStorageAccount primary, AzureJobsStorageAccount dr)
	{
		PrimaryAccount = primary;
		DrAccount = dr;
	}
}
