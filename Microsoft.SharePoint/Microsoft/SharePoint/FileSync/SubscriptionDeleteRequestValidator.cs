using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340C RID: 13324
	internal class SubscriptionDeleteRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1DA RID: 127450 RVA: 0x00AB4248 File Offset: 0x00AB2448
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
