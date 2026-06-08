using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class ItemsResponseBuilder : SyncQueryResponseBuilder
{
	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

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
