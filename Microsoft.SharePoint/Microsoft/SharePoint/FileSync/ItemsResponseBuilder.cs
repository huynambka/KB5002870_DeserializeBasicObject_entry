using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341A RID: 13338
	internal class ItemsResponseBuilder : SyncQueryResponseBuilder
	{
		// Token: 0x0601F220 RID: 127520 RVA: 0x00AB59DC File Offset: 0x00AB3BDC
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F221 RID: 127521 RVA: 0x00AB59E4 File Offset: 0x00AB3BE4
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncQueryResults responseData)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (statusCode == HttpStatusCode.OK && responseData.SyncToken.HasMoreData)
			{
				nameValueCollection.Add("X-HasMoreData", "True");
			}
			return nameValueCollection;
		}
	}
}
