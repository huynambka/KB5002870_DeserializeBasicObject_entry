using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003411 RID: 13329
	internal class StatsRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1FE RID: 127486 RVA: 0x00AB579F File Offset: 0x00AB399F
		protected override bool IsRequestValid()
		{
			base.StatusCode = HttpStatusCode.NotImplemented;
			return true;
		}
	}
}
