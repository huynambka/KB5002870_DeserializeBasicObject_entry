using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IVersions
{
	SPChunkedStringBuffer GetVersions(string fileName, UrlMetadata urlMetadata);

	SPChunkedStringBuffer RestoreVersion(string fileName, string fileVersion, UrlMetadata urlMetadata);

	SPChunkedStringBuffer DeleteVersion(string fileName, string fileVersion, UrlMetadata urlMetadata);

	SPChunkedStringBuffer DeleteAllVersions(string fileName, UrlMetadata urlMetadata);
}
