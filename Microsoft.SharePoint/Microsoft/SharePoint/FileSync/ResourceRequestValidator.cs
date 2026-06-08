using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003408 RID: 13320
	internal class ResourceRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1CF RID: 127439 RVA: 0x00AB3FCF File Offset: 0x00AB21CF
		protected override bool IsRequestValid()
		{
			if (!base.ContainsInvalidQueryString() && base.IsContentType("Application/Xml"))
			{
				base.StatusCode = HttpStatusCode.OK;
				return true;
			}
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}
	}
}
