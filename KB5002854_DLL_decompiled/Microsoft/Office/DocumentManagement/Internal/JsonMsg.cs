namespace Microsoft.Office.DocumentManagement.Internal;

public class JsonMsg
{
	public string MySiteUrl { get; set; }

	public string MySiteName { get; set; }

	public string PortalUrl { get; set; }

	public string Notification { get; set; }

	public JsonMsg()
	{
		MySiteUrl = string.Empty;
		MySiteName = string.Empty;
		PortalUrl = string.Empty;
		Notification = string.Empty;
	}
}
