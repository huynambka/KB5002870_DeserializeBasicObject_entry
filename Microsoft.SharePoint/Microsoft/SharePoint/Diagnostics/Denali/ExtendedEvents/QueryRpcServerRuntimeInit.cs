using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A22 RID: 10786
	internal sealed class QueryRpcServerRuntimeInit : SqlDenaliExtendedEvent
	{
		// Token: 0x170081EA RID: 33258
		// (get) Token: 0x06019FC9 RID: 106441 RVA: 0x009402AF File Offset: 0x0093E4AF
		// (set) Token: 0x06019FCA RID: 106442 RVA: 0x009402B7 File Offset: 0x0093E4B7
		public string TableName { get; set; }

		// Token: 0x170081EB RID: 33259
		// (get) Token: 0x06019FCB RID: 106443 RVA: 0x009402C0 File Offset: 0x0093E4C0
		// (set) Token: 0x06019FCC RID: 106444 RVA: 0x009402C8 File Offset: 0x0093E4C8
		public string IndexName { get; set; }

		// Token: 0x170081EC RID: 33260
		// (get) Token: 0x06019FCD RID: 106445 RVA: 0x009402D1 File Offset: 0x0093E4D1
		// (set) Token: 0x06019FCE RID: 106446 RVA: 0x009402D9 File Offset: 0x0093E4D9
		public string SchemaName { get; set; }

		// Token: 0x170081ED RID: 33261
		// (get) Token: 0x06019FCF RID: 106447 RVA: 0x009402E2 File Offset: 0x0093E4E2
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_init";
			}
		}

		// Token: 0x06019FD0 RID: 106448 RVA: 0x009402EC File Offset: 0x0093E4EC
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
