using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A26 RID: 10790
	internal sealed class QueryRpcSetRange : SqlDenaliExtendedEvent
	{
		// Token: 0x170081F9 RID: 33273
		// (get) Token: 0x06019FEB RID: 106475 RVA: 0x009404B1 File Offset: 0x0093E6B1
		// (set) Token: 0x06019FEC RID: 106476 RVA: 0x009404B9 File Offset: 0x0093E6B9
		public ulong Accessor { get; set; }

		// Token: 0x170081FA RID: 33274
		// (get) Token: 0x06019FED RID: 106477 RVA: 0x009404C2 File Offset: 0x0093E6C2
		// (set) Token: 0x06019FEE RID: 106478 RVA: 0x009404CA File Offset: 0x0093E6CA
		public ulong AccessorBindings { get; set; }

		// Token: 0x170081FB RID: 33275
		// (get) Token: 0x06019FEF RID: 106479 RVA: 0x009404D3 File Offset: 0x0093E6D3
		// (set) Token: 0x06019FF0 RID: 106480 RVA: 0x009404DB File Offset: 0x0093E6DB
		public uint AccessorBufferSize { get; set; }

		// Token: 0x170081FC RID: 33276
		// (get) Token: 0x06019FF1 RID: 106481 RVA: 0x009404E4 File Offset: 0x0093E6E4
		// (set) Token: 0x06019FF2 RID: 106482 RVA: 0x009404EC File Offset: 0x0093E6EC
		public SqlserverRangeOptions RangeOptions { get; set; }

		// Token: 0x170081FD RID: 33277
		// (get) Token: 0x06019FF3 RID: 106483 RVA: 0x009404F5 File Offset: 0x0093E6F5
		// (set) Token: 0x06019FF4 RID: 106484 RVA: 0x009404FD File Offset: 0x0093E6FD
		public bool UseLocalRowset { get; set; }

		// Token: 0x170081FE RID: 33278
		// (get) Token: 0x06019FF5 RID: 106485 RVA: 0x00940506 File Offset: 0x0093E706
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_set_range";
			}
		}

		// Token: 0x06019FF6 RID: 106486 RVA: 0x00940510 File Offset: 0x0093E710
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
				this.RangeOptions = (SqlserverRangeOptions)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
