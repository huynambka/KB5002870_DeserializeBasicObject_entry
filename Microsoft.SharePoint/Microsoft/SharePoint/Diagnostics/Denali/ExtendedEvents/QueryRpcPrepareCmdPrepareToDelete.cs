using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A04 RID: 10756
	internal sealed class QueryRpcPrepareCmdPrepareToDelete : SqlDenaliExtendedEvent
	{
		// Token: 0x17008169 RID: 33129
		// (get) Token: 0x06019EA9 RID: 106153 RVA: 0x0093F075 File Offset: 0x0093D275
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_prepare_to_delete";
			}
		}

		// Token: 0x06019EAA RID: 106154 RVA: 0x0093F07C File Offset: 0x0093D27C
		public override void SetData(int id, string value)
		{
		}
	}
}
