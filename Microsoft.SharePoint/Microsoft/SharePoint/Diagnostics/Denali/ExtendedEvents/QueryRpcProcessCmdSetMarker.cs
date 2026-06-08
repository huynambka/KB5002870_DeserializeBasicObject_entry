using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A13 RID: 10771
	internal sealed class QueryRpcProcessCmdSetMarker : SqlDenaliExtendedEvent
	{
		// Token: 0x1700818F RID: 33167
		// (get) Token: 0x06019F04 RID: 106244 RVA: 0x0093F595 File Offset: 0x0093D795
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_set_marker";
			}
		}

		// Token: 0x06019F05 RID: 106245 RVA: 0x0093F59C File Offset: 0x0093D79C
		public override void SetData(int id, string value)
		{
		}
	}
}
