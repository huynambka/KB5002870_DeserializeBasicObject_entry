using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003400 RID: 13312
	internal class StatsRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A057 RID: 41047
		// (get) Token: 0x0601F173 RID: 127347 RVA: 0x00AB3401 File Offset: 0x00AB1601
		public override RequestType RequestType
		{
			get
			{
				return RequestType.Stats;
			}
		}

		// Token: 0x0601F174 RID: 127348 RVA: 0x00AB3408 File Offset: 0x00AB1608
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<string> syncResponseBuilder = new StatsResponseBuilder();
			return syncResponseBuilder.BuildResponse(null);
		}

		// Token: 0x0601F175 RID: 127349 RVA: 0x00AB3422 File Offset: 0x00AB1622
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new StatsRequestValidator();
		}
	}
}
