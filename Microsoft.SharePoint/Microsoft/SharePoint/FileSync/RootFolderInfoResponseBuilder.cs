using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003419 RID: 13337
	internal class RootFolderInfoResponseBuilder : SyncQueryResponseBuilder
	{
		// Token: 0x0601F21D RID: 127517 RVA: 0x00AB5951 File Offset: 0x00AB3B51
		protected override string GetContentType()
		{
			return "Text/Xml";
		}

		// Token: 0x0601F21E RID: 127518 RVA: 0x00AB5958 File Offset: 0x00AB3B58
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncQueryResults responseData)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (statusCode == HttpStatusCode.OK && responseData.SyncToken.HasMoreData)
			{
				nameValueCollection.Add("X-HasMoreData", "True");
			}
			string quotaStateStringValue = SyncUtils.GetQuotaStateStringValue(responseData.QuotaState);
			if (!string.IsNullOrEmpty(quotaStateStringValue))
			{
				nameValueCollection.Add("X-QuotaState", quotaStateStringValue);
			}
			if (responseData.SyncRestrictions != SyncRestrictedFeatures.None)
			{
				nameValueCollection.Add("X-SyncRestrictions", responseData.SyncRestrictions.ToString());
			}
			return nameValueCollection;
		}
	}
}
