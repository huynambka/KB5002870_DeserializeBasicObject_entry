using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A09 RID: 10761
	internal sealed class QueryRpcPrepareCmdWakeUp : SqlDenaliExtendedEvent
	{
		// Token: 0x17008179 RID: 33145
		// (get) Token: 0x06019ECE RID: 106190 RVA: 0x0093F2B1 File Offset: 0x0093D4B1
		// (set) Token: 0x06019ECF RID: 106191 RVA: 0x0093F2B9 File Offset: 0x0093D4B9
		public string TableName { get; set; }

		// Token: 0x1700817A RID: 33146
		// (get) Token: 0x06019ED0 RID: 106192 RVA: 0x0093F2C2 File Offset: 0x0093D4C2
		// (set) Token: 0x06019ED1 RID: 106193 RVA: 0x0093F2CA File Offset: 0x0093D4CA
		public string IndexName { get; set; }

		// Token: 0x1700817B RID: 33147
		// (get) Token: 0x06019ED2 RID: 106194 RVA: 0x0093F2D3 File Offset: 0x0093D4D3
		// (set) Token: 0x06019ED3 RID: 106195 RVA: 0x0093F2DB File Offset: 0x0093D4DB
		public string SchemaName { get; set; }

		// Token: 0x1700817C RID: 33148
		// (get) Token: 0x06019ED4 RID: 106196 RVA: 0x0093F2E4 File Offset: 0x0093D4E4
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_wake_up";
			}
		}

		// Token: 0x06019ED5 RID: 106197 RVA: 0x0093F2EC File Offset: 0x0093D4EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TableName = value;
				return;
			case 1:
				this.IndexName = value;
				return;
			case 2:
				this.SchemaName = value;
				return;
			default:
				return;
			}
		}
	}
}
