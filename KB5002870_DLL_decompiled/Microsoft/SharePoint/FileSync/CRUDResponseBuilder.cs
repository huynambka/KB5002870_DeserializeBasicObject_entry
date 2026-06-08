using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class CRUDResponseBuilder : SyncResponseBuilderBase<SyncRecordCollection>
{
	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

	protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncRecordCollection responseData)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (statusCode == HttpStatusCode.OK && responseData.SyncToken != null)
		{
			string encodedString = SyncToken.GetEncodedString(responseData.SyncToken);
			if (!string.IsNullOrWhiteSpace(encodedString))
			{
				nameValueCollection.Add("X-SyncToken", encodedString);
			}
		}
		return nameValueCollection;
	}

	protected override Stream GetResponseContentStream(SyncRecordCollection responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<SyncRecordCollection> xmlBuilder = new CrudXmlBuilder();
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}
}
