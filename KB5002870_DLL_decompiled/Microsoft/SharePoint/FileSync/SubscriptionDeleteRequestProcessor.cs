using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionDeleteRequestProcessor : SyncRequestProcessorBase
{
	public override RequestType RequestType => RequestType.SubscriptionDelete;

	protected override SyncResponseContext ProcessSyncRequest()
	{
		ISyncResponseBuilder<string> syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.NoContent);
		string uriParameter = SyncUtils.GetUriParameter(UriParameterType.SubscriptionId, base.RequestContext.UriParameters);
		bool deleteAll = false;
		if (base.RequestContext.Headers.TryGetValue(HeaderType.XEnableDeleteAllSubscriptions, out var value) && string.Equals(value, "True", StringComparison.OrdinalIgnoreCase))
		{
			deleteAll = true;
		}
		base.DataRetriever.DeleteSubscription(uriParameter, deleteAll);
		return syncResponseBuilder.BuildResponse(null);
	}

	protected override ISyncRequestValidator GetRequestValidator()
	{
		return new SubscriptionDeleteRequestValidator();
	}
}
