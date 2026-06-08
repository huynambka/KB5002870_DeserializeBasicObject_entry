using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0F RID: 10767
	internal sealed class QueryRpcProcessCmdInsertRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008187 RID: 33159
		// (get) Token: 0x06019EF0 RID: 106224 RVA: 0x0093F48A File Offset: 0x0093D68A
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_insert_row";
			}
		}

		// Token: 0x06019EF1 RID: 106225 RVA: 0x0093F491 File Offset: 0x0093D691
		public override void SetData(int id, string value)
		{
		}
	}
}
