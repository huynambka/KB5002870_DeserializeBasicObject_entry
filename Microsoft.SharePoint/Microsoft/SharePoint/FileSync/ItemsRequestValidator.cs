using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003407 RID: 13319
	internal class ItemsRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1CD RID: 127437 RVA: 0x00AB3F6C File Offset: 0x00AB216C
		protected override bool IsRequestValid()
		{
			if (!base.ContainsInvalidQueryString() && base.IsItemDepth())
			{
				base.GetItemWeb3sPaging();
				base.StatusCode = HttpStatusCode.OK;
				if (base.RequestHeaders.ContainsKey(HeaderType.IfMatch))
				{
					base.ETagToMatch = base.RequestHeaders[HeaderType.IfMatch];
				}
				return true;
			}
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}
	}
}
