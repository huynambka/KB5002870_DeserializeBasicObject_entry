namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface IGbwListProperty
{
	string this[string key] { get; set; }

	void Update();
}
