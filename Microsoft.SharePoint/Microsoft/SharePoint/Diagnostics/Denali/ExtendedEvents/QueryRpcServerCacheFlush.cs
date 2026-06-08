using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A16 RID: 10774
	internal sealed class QueryRpcServerCacheFlush : SqlDenaliExtendedEvent
	{
		// Token: 0x17008195 RID: 33173
		// (get) Token: 0x06019F13 RID: 106259 RVA: 0x0093F653 File Offset: 0x0093D853
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_cache_flush";
			}
		}

		// Token: 0x06019F14 RID: 106260 RVA: 0x0093F65A File Offset: 0x0093D85A
		public override void SetData(int id, string value)
		{
		}
	}
}
