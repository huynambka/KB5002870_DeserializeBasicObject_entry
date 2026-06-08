using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionGetResponseBuilder : SyncResponseBuilderBase<SyncSubscriptionResult>
{
	protected override HttpStatusCode GetHttpStatusCode(SyncSubscriptionResult responseData)
	{
		if (!string.IsNullOrEmpty(responseData.SubscriptionId))
		{
			return HttpStatusCode.OK;
		}
		return HttpStatusCode.BadRequest;
	}

	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

	protected override Stream GetResponseContentStream(SyncSubscriptionResult responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<SyncSubscriptionResult> xmlBuilder = new SubscriptionXmlBuilder(SubscriptionOperationType.Query);
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}
}
