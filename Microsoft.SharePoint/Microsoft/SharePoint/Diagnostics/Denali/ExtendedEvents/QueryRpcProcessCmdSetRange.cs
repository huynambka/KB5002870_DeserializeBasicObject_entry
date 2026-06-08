using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A14 RID: 10772
	internal sealed class QueryRpcProcessCmdSetRange : SqlDenaliExtendedEvent
	{
		// Token: 0x17008190 RID: 33168
		// (get) Token: 0x06019F07 RID: 106247 RVA: 0x0093F5A6 File Offset: 0x0093D7A6
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_set_range";
			}
		}

		// Token: 0x06019F08 RID: 106248 RVA: 0x0093F5AD File Offset: 0x0093D7AD
		public override void SetData(int id, string value)
		{
		}
	}
}
