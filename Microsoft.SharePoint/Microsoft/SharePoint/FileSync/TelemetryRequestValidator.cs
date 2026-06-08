using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003410 RID: 13328
	internal class TelemetryRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1FC RID: 127484 RVA: 0x00AB5789 File Offset: 0x00AB3989
		protected override bool IsRequestValid()
		{
			base.StatusCode = HttpStatusCode.NotImplemented;
			return true;
		}
	}
}
