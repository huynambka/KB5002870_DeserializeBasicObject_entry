using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FF RID: 10751
	internal sealed class QueryRpcPrepareCmdDeleteRow : SqlDenaliExtendedEvent
	{
		// Token: 0x1700815A RID: 33114
		// (get) Token: 0x06019E86 RID: 106118 RVA: 0x0093EE5D File Offset: 0x0093D05D
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_delete_row";
			}
		}

		// Token: 0x06019E87 RID: 106119 RVA: 0x0093EE64 File Offset: 0x0093D064
		public override void SetData(int id, string value)
		{
		}
	}
}
