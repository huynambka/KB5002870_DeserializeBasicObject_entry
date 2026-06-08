using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class FileManifestReponseBuilder : SyncResponseBuilderBase<FileManifestResult>
{
	protected override HttpStatusCode GetHttpStatusCode(FileManifestResult responseData)
	{
		if (responseData.ManifestStream == null)
		{
			return HttpStatusCode.BadRequest;
		}
		return HttpStatusCode.OK;
	}

	protected override string GetContentType()
	{
		return "application/signature";
	}

	protected override Stream GetResponseContentStream(FileManifestResult responseData)
	{
		return responseData.ManifestStream;
	}

	protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, FileManifestResult responseData)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (statusCode == HttpStatusCode.OK)
		{
			nameValueCollection.Add("Content-Length", responseData.ManifestStream.Length.ToString());
			nameValueCollection.Add("X-ResourceID", responseData.ResourceID);
			nameValueCollection.Add("ETag", responseData.ETag);
		}
		return nameValueCollection;
	}
}
