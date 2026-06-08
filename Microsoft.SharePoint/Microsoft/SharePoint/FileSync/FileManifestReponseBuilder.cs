using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003423 RID: 13347
	internal class FileManifestReponseBuilder : SyncResponseBuilderBase<FileManifestResult>
	{
		// Token: 0x0601F241 RID: 127553 RVA: 0x00AB61C2 File Offset: 0x00AB43C2
		protected override HttpStatusCode GetHttpStatusCode(FileManifestResult responseData)
		{
			if (responseData.ManifestStream == null)
			{
				return HttpStatusCode.BadRequest;
			}
			return HttpStatusCode.OK;
		}

		// Token: 0x0601F242 RID: 127554 RVA: 0x00AB61D7 File Offset: 0x00AB43D7
		protected override string GetContentType()
		{
			return "application/signature";
		}

		// Token: 0x0601F243 RID: 127555 RVA: 0x00AB61DE File Offset: 0x00AB43DE
		protected override Stream GetResponseContentStream(FileManifestResult responseData)
		{
			return responseData.ManifestStream;
		}

		// Token: 0x0601F244 RID: 127556 RVA: 0x00AB61E8 File Offset: 0x00AB43E8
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
}
