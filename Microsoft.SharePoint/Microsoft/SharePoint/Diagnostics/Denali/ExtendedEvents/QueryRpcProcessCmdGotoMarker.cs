using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0E RID: 10766
	internal sealed class QueryRpcProcessCmdGotoMarker : SqlDenaliExtendedEvent
	{
		// Token: 0x17008186 RID: 33158
		// (get) Token: 0x06019EED RID: 106221 RVA: 0x0093F479 File Offset: 0x0093D679
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_goto_marker";
			}
		}

		// Token: 0x06019EEE RID: 106222 RVA: 0x0093F480 File Offset: 0x0093D680
		public override void SetData(int id, string value)
		{
		}
	}
}
