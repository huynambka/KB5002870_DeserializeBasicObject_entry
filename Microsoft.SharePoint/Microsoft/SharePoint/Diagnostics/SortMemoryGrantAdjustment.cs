using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBE RID: 11198
	internal sealed class SortMemoryGrantAdjustment : SqlExtendedEvent
	{
		// Token: 0x170089CF RID: 35279
		// (get) Token: 0x0601B0F0 RID: 110832 RVA: 0x009527B1 File Offset: 0x009509B1
		// (set) Token: 0x0601B0F1 RID: 110833 RVA: 0x009527B9 File Offset: 0x009509B9
		public ulong RowsetId { get; set; }

		// Token: 0x170089D0 RID: 35280
		// (get) Token: 0x0601B0F2 RID: 110834 RVA: 0x009527C2 File Offset: 0x009509C2
		// (set) Token: 0x0601B0F3 RID: 110835 RVA: 0x009527CA File Offset: 0x009509CA
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170089D1 RID: 35281
		// (get) Token: 0x0601B0F4 RID: 110836 RVA: 0x009527D3 File Offset: 0x009509D3
		// (set) Token: 0x0601B0F5 RID: 110837 RVA: 0x009527DB File Offset: 0x009509DB
		public ushort DatabaseId { get; set; }

		// Token: 0x170089D2 RID: 35282
		// (get) Token: 0x0601B0F6 RID: 110838 RVA: 0x009527E4 File Offset: 0x009509E4
		// (set) Token: 0x0601B0F7 RID: 110839 RVA: 0x009527EC File Offset: 0x009509EC
		public ushort FilegroupId { get; set; }

		// Token: 0x170089D3 RID: 35283
		// (get) Token: 0x0601B0F8 RID: 110840 RVA: 0x009527F5 File Offset: 0x009509F5
		// (set) Token: 0x0601B0F9 RID: 110841 RVA: 0x009527FD File Offset: 0x009509FD
		public uint PreviousGrantInPages { get; set; }

		// Token: 0x170089D4 RID: 35284
		// (get) Token: 0x0601B0FA RID: 110842 RVA: 0x00952806 File Offset: 0x00950A06
		// (set) Token: 0x0601B0FB RID: 110843 RVA: 0x0095280E File Offset: 0x00950A0E
		public uint RequestedGrantInPages { get; set; }

		// Token: 0x170089D5 RID: 35285
		// (get) Token: 0x0601B0FC RID: 110844 RVA: 0x00952817 File Offset: 0x00950A17
		// (set) Token: 0x0601B0FD RID: 110845 RVA: 0x0095281F File Offset: 0x00950A1F
		public uint GrantDeltaInPages { get; set; }

		// Token: 0x170089D6 RID: 35286
		// (get) Token: 0x0601B0FE RID: 110846 RVA: 0x00952828 File Offset: 0x00950A28
		// (set) Token: 0x0601B0FF RID: 110847 RVA: 0x00952830 File Offset: 0x00950A30
		public uint NewGrantInPages { get; set; }

		// Token: 0x170089D7 RID: 35287
		// (get) Token: 0x0601B100 RID: 110848 RVA: 0x00952839 File Offset: 0x00950A39
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_memory_grant_adjustment";
			}
		}

		// Token: 0x0601B101 RID: 110849 RVA: 0x00952840 File Offset: 0x00950A40
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AllocationUnitId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.PreviousGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RequestedGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.GrantDeltaInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.NewGrantInPages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
