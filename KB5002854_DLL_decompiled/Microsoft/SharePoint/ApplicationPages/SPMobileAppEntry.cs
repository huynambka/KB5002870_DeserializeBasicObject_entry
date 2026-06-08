namespace Microsoft.SharePoint.ApplicationPages;

internal class SPMobileAppEntry
{
	public string platform { get; private set; }

	public string id { get; private set; }

	public SPMobileAppEntry()
	{
		platform = "play";
		id = "com.microsoft.sharepoint";
	}
}
