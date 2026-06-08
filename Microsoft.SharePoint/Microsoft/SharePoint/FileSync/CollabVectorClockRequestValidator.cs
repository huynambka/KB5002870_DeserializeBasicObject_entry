using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003413 RID: 13331
	internal class CollabVectorClockRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F202 RID: 127490 RVA: 0x00AB57CB File Offset: 0x00AB39CB
		protected override bool IsRequestValid()
		{
			if (string.IsNullOrWhiteSpace(base.ResourceID))
			{
				throw new ClientSyncBadRequestException("Resource id is null");
			}
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
	}
}
