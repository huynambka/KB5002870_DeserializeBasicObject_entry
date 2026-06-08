using System.ComponentModel;

namespace Microsoft.SharePoint.Client.Utilities;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class UploadStatusPropertyNames
{
	public const string ExpectedContentRange = "ExpectedContentRange";

	public const string ExpirationDateTime = "ExpirationDateTime";

	public const string UploadId = "UploadId";
}
