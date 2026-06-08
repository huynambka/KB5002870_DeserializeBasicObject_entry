using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003405 RID: 13317
	internal class SyncScopeRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1C9 RID: 127433 RVA: 0x00AB3E5B File Offset: 0x00AB205B
		protected override bool IsRequestValid()
		{
			if (string.IsNullOrWhiteSpace(base.SyncScopeID))
			{
				throw new ClientSyncBadRequestException("Sync scope id is null");
			}
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
	}
}
