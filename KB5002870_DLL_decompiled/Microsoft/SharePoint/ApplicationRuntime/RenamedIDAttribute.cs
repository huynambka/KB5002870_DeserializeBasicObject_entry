namespace Microsoft.SharePoint.ApplicationRuntime;

internal class RenamedIDAttribute
{
	internal string OriginalID;

	internal string NewID;

	internal RenamedIDAttribute(string originalID, string newID)
	{
		OriginalID = originalID;
		NewID = newID;
	}
}
