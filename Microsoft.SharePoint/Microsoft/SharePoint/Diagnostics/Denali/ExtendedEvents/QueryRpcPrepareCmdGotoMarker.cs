using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A02 RID: 10754
	internal sealed class QueryRpcPrepareCmdGotoMarker : SqlDenaliExtendedEvent
	{
		// Token: 0x17008163 RID: 33123
		// (get) Token: 0x06019E9B RID: 106139 RVA: 0x0093EFA3 File Offset: 0x0093D1A3
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_goto_marker";
			}
		}

		// Token: 0x06019E9C RID: 106140 RVA: 0x0093EFAA File Offset: 0x0093D1AA
		public override void SetData(int id, string value)
		{
		}
	}
}
