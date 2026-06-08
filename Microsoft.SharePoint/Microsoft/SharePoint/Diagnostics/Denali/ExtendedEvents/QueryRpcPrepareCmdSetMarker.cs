using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A06 RID: 10758
	internal sealed class QueryRpcPrepareCmdSetMarker : SqlDenaliExtendedEvent
	{
		// Token: 0x1700816E RID: 33134
		// (get) Token: 0x06019EB5 RID: 106165 RVA: 0x0093F11F File Offset: 0x0093D31F
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_set_marker";
			}
		}

		// Token: 0x06019EB6 RID: 106166 RVA: 0x0093F126 File Offset: 0x0093D326
		public override void SetData(int id, string value)
		{
		}
	}
}
