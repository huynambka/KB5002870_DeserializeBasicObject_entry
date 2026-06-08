using System.Collections.Specialized;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionResponseBuilder : SyncResponseBuilderBase<SyncSubscriptionResult>
{
	protected override HttpStatusCode GetHttpStatusCode(SyncSubscriptionResult responseData)
	{
		if (!string.IsNullOrEmpty(responseData.SubscriptionId))
		{
			return HttpStatusCode.Created;
		}
		return HttpStatusCode.BadRequest;
	}

	protected override string GetContentType()
	{
		return "Application/Web3s+xml";
	}

	protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, SyncSubscriptionResult responseData)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (statusCode == HttpStatusCode.Created)
		{
			if (string.IsNullOrWhiteSpace(responseData.ChannelUri))
			{
				ULS.SendTraceTag(4777304u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SubscriptionResponseBuilder.GetResponseHeaders: ChannelUri is null. SubscriptionId: {0}.", responseData.SubscriptionId);
				throw new ClientSyncInternalServerErrorException("ChannelUri is null.");
			}
			nameValueCollection.Add("Content-Location", responseData.SubscriptionIdUri);
			nameValueCollection.Add("Location", responseData.SubscriptionIdUri);
		}
		return nameValueCollection;
	}

	protected override Stream GetResponseContentStream(SyncSubscriptionResult responseData)
	{
		Stream result = null;
		if (responseData != null)
		{
			IXmlBuilder<SyncSubscriptionResult> xmlBuilder = new SubscriptionXmlBuilder(SubscriptionOperationType.Subscribe);
			result = xmlBuilder.BuildXmlStream(responseData);
		}
		return result;
	}
}
