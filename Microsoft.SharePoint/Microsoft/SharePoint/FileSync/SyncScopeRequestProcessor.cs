using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F4 RID: 13300
	internal class SyncScopeRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A048 RID: 41032
		// (get) Token: 0x0601F137 RID: 127287 RVA: 0x00AB26B3 File Offset: 0x00AB08B3
		public override RequestType RequestType
		{
			get
			{
				return RequestType.SyncScope;
			}
		}

		// Token: 0x0601F138 RID: 127288 RVA: 0x00AB26B6 File Offset: 0x00AB08B6
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new SyncScopeRequestValidator();
		}

		// Token: 0x0601F139 RID: 127289 RVA: 0x00AB26C0 File Offset: 0x00AB08C0
		protected override SyncResponseContext ProcessSyncRequest()
		{
			SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.OK);
			return syncResponseBuilder.BuildResponse(null);
		}
	}
}
