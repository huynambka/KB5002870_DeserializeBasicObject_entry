namespace Microsoft.SharePoint.Linq;

internal class SPDataFolderScope
{
	public object FolderUrl { get; set; }

	public bool Recursive { get; set; }

	public bool FromScopeToFolder { get; set; }
}
