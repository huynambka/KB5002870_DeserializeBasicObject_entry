using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340D RID: 13325
	internal class SubscriptionGetRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1DC RID: 127452 RVA: 0x00AB42A4 File Offset: 0x00AB24A4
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
}
