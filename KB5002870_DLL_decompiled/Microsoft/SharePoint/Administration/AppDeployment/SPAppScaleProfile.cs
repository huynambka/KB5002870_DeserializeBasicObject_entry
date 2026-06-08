namespace Microsoft.SharePoint.Administration.AppDeployment;

public class SPAppScaleProfile
{
	public int RemoteWebSiteInstanceCount { get; private set; }

	public string MaxDatabaseSize { get; private set; }

	public SPAppScaleProfile(int remoteWebSiteInstanceCount, string maxDatabaseSize)
	{
		RemoteWebSiteInstanceCount = remoteWebSiteInstanceCount;
		MaxDatabaseSize = maxDatabaseSize;
	}
}
