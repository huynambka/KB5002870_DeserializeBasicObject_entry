using System.IO;

namespace Microsoft.SharePoint.FileSync;

internal class FileManifestResult
{
	public Stream ManifestStream { get; private set; }

	public string ResourceID { get; private set; }

	public string ETag { get; private set; }

	public FileManifestResult(Stream manifestStream, string ResourceId, string eTag)
	{
		ManifestStream = manifestStream;
		ResourceID = ResourceId;
		ETag = eTag;
	}

	public FileManifestResult()
	{
	}
}
