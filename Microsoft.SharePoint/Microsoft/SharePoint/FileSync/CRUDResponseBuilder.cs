using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341C RID: 13340
	internal class CRUDResponseBuilder : SyncResponseBuilderBase<SyncRecordCollection>
	{
		// Token: 0x0601F229 RID: 127529 RVA: 0x00AB5DAE File Offset: 0x00AB3FAE
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F22A RID: 127530 RVA: 0x00AB5DB8 File Offset: 0x00AB3FB8
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncRecordCollection responseData)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (statusCode == HttpStatusCode.OK && responseData.SyncToken != null)
			{
				string encodedString = SyncToken.GetEncodedString(responseData.SyncToken, false);
				if (!string.IsNullOrWhiteSpace(encodedString))
				{
					nameValueCollection.Add("X-SyncToken", encodedString);
				}
			}
			return nameValueCollection;
		}

		// Token: 0x0601F22B RID: 127531 RVA: 0x00AB5E00 File Offset: 0x00AB4000
		protected override Stream GetResponseContentStream(SyncRecordCollection responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<SyncRecordCollection> xmlBuilder = new CrudXmlBuilder();
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}
	}
}
