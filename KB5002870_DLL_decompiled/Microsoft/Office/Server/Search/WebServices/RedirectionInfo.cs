namespace Microsoft.Office.Server.Search.WebServices;

public class RedirectionInfo
{
	public bool IsRedirectionNeeded;

	public string Location;

	public string RedirectionType;

	public RedirectionInfo()
	{
		IsRedirectionNeeded = false;
		Location = string.Empty;
		RedirectionType = string.Empty;
	}
}
