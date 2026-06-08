using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A10 RID: 10768
	internal sealed class QueryRpcProcessCmdLobAction : SqlDenaliExtendedEvent
	{
		// Token: 0x17008188 RID: 33160
		// (get) Token: 0x06019EF3 RID: 106227 RVA: 0x0093F49B File Offset: 0x0093D69B
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_lob_action";
			}
		}

		// Token: 0x06019EF4 RID: 106228 RVA: 0x0093F4A2 File Offset: 0x0093D6A2
		public override void SetData(int id, string value)
		{
		}
	}
}
