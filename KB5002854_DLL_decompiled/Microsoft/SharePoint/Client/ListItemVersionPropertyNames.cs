using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ListItemVersionPropertyNames
{
	public const string Created = "Created";

	public const string IsCurrentVersion = "IsCurrentVersion";

	public const string VersionId = "VersionId";

	public const string VersionLabel = "VersionLabel";
}
