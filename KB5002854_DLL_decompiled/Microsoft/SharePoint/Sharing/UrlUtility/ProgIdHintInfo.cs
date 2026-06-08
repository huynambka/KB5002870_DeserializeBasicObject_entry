namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class ProgIdHintInfo
{
	public string[] ProgIds;

	public string Hint;

	public ProgIdHintInfo(string[] progIds, string hint)
	{
		ProgIds = progIds;
		Hint = hint;
	}
}
