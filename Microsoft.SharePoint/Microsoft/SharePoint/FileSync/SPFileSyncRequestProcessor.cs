using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F3 RID: 13299
	internal class SPFileSyncRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A047 RID: 41031
		// (get) Token: 0x0601F133 RID: 127283 RVA: 0x00AB2683 File Offset: 0x00AB0883
		public override RequestType RequestType
		{
			get
			{
				return RequestType.SPFileSync;
			}
		}

		// Token: 0x0601F134 RID: 127284 RVA: 0x00AB2686 File Offset: 0x00AB0886
		protected override SyncContext GetSyncDataRetriever()
		{
			return null;
		}

		// Token: 0x0601F135 RID: 127285 RVA: 0x00AB268C File Offset: 0x00AB088C
		protected override SyncResponseContext ProcessSyncRequest()
		{
			SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(HttpStatusCode.OK);
			return syncResponseBuilder.BuildResponse(null);
		}
	}
}
