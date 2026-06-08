using System;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341F RID: 13343
	internal class SubscriptionDeleteResponseBuilder : SyncResponseBuilderBase<bool>
	{
		// Token: 0x0601F237 RID: 127543 RVA: 0x00AB6142 File Offset: 0x00AB4342
		protected override HttpStatusCode GetHttpStatusCode(bool bSuccess)
		{
			if (bSuccess)
			{
				return HttpStatusCode.NoContent;
			}
			return HttpStatusCode.BadRequest;
		}

		// Token: 0x0601F238 RID: 127544 RVA: 0x00AB6152 File Offset: 0x00AB4352
		protected override string GetContentType()
		{
			return "Application/Web3s+xml";
		}

		// Token: 0x0601F239 RID: 127545 RVA: 0x00AB6159 File Offset: 0x00AB4359
		protected override Stream GetResponseContentStream(bool responseData)
		{
			return null;
		}
	}
}
