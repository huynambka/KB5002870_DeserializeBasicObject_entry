using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class RootFolderInfoResponseBuilder : SyncQueryResponseBuilder
{
	protected override string GetContentType()
	{
		return "Text/Xml";
	}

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
