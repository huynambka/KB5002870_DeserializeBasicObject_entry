namespace Microsoft.SharePoint.FileSync;

internal class DocumentIrmState
{
	public bool Enabled { get; set; }

	public int DocumentAccessExpireDays { get; set; }

	public int PolicyState { get; set; }
}
