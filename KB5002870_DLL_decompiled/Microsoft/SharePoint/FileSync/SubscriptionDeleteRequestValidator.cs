using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class SubscriptionDeleteRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (string.IsNullOrWhiteSpace(base.SyncScopeID))
		{
			throw new ClientSyncBadRequestException("Sync scope id is null");
		}
		string uriParameter = SyncUtils.GetUriParameter(UriParameterType.SubscriptionId, base.UriParameters);
		if (string.IsNullOrWhiteSpace(uriParameter))
		{
			throw new ClientSyncBadRequestException("Sync SubscriptionId is null");
		}
		base.StatusCode = HttpStatusCode.OK;
		return true;
	}
}
