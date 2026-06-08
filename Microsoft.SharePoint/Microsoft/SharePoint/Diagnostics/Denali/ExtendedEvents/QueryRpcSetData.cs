using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A25 RID: 10789
	internal sealed class QueryRpcSetData : SqlDenaliExtendedEvent
	{
		// Token: 0x170081F4 RID: 33268
		// (get) Token: 0x06019FE0 RID: 106464 RVA: 0x009403F1 File Offset: 0x0093E5F1
		// (set) Token: 0x06019FE1 RID: 106465 RVA: 0x009403F9 File Offset: 0x0093E5F9
		public ulong Accessor { get; set; }

		// Token: 0x170081F5 RID: 33269
		// (get) Token: 0x06019FE2 RID: 106466 RVA: 0x00940402 File Offset: 0x0093E602
		// (set) Token: 0x06019FE3 RID: 106467 RVA: 0x0094040A File Offset: 0x0093E60A
		public ulong AccessorBindings { get; set; }

		// Token: 0x170081F6 RID: 33270
		// (get) Token: 0x06019FE4 RID: 106468 RVA: 0x00940413 File Offset: 0x0093E613
		// (set) Token: 0x06019FE5 RID: 106469 RVA: 0x0094041B File Offset: 0x0093E61B
		public uint AccessorBufferSize { get; set; }

		// Token: 0x170081F7 RID: 33271
		// (get) Token: 0x06019FE6 RID: 106470 RVA: 0x00940424 File Offset: 0x0093E624
		// (set) Token: 0x06019FE7 RID: 106471 RVA: 0x0094042C File Offset: 0x0093E62C
		public bool UseLocalRowset { get; set; }

		// Token: 0x170081F8 RID: 33272
		// (get) Token: 0x06019FE8 RID: 106472 RVA: 0x00940435 File Offset: 0x0093E635
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_set_data";
			}
		}

		// Token: 0x06019FE9 RID: 106473 RVA: 0x0094043C File Offset: 0x0093E63C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
