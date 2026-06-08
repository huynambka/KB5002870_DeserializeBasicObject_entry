using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A23 RID: 10787
	internal sealed class QueryRpcServerRuntimeWakeUp : SqlDenaliExtendedEvent
	{
		// Token: 0x170081EE RID: 33262
		// (get) Token: 0x06019FD2 RID: 106450 RVA: 0x0094032D File Offset: 0x0093E52D
		// (set) Token: 0x06019FD3 RID: 106451 RVA: 0x00940335 File Offset: 0x0093E535
		public string TableName { get; set; }

		// Token: 0x170081EF RID: 33263
		// (get) Token: 0x06019FD4 RID: 106452 RVA: 0x0094033E File Offset: 0x0093E53E
		// (set) Token: 0x06019FD5 RID: 106453 RVA: 0x00940346 File Offset: 0x0093E546
		public string IndexName { get; set; }

		// Token: 0x170081F0 RID: 33264
		// (get) Token: 0x06019FD6 RID: 106454 RVA: 0x0094034F File Offset: 0x0093E54F
		// (set) Token: 0x06019FD7 RID: 106455 RVA: 0x00940357 File Offset: 0x0093E557
		public string SchemaName { get; set; }

		// Token: 0x170081F1 RID: 33265
		// (get) Token: 0x06019FD8 RID: 106456 RVA: 0x00940360 File Offset: 0x0093E560
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_server_runtime_wake_up";
			}
		}

		// Token: 0x06019FD9 RID: 106457 RVA: 0x00940368 File Offset: 0x0093E568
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
