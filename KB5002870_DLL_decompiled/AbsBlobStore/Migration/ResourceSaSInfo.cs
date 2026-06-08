namespace AbsBlobStore.Migration;

public class ResourceSaSInfo
{
	public string AccountName { get; set; }

	public string ResourceName { get; set; }

	public string SasToken { get; set; }

	public ResourceSaSInfo()
	{
	}

	public ResourceSaSInfo(string accountName, string resourceName, string sasToken)
	{
		AccountName = accountName;
		ResourceName = resourceName;
		SasToken = sasToken;
	}
}
