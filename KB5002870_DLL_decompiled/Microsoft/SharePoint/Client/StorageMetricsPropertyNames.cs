using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class StorageMetricsPropertyNames
{
	public const string LastModified = "LastModified";

	public const string TotalFileCount = "TotalFileCount";

	public const string TotalFileStreamSize = "TotalFileStreamSize";

	public const string TotalSize = "TotalSize";
}
