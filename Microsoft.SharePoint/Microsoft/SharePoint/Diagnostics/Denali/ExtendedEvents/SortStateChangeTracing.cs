using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A53 RID: 10835
	internal sealed class SortStateChangeTracing : SqlDenaliExtendedEvent
	{
		// Token: 0x170082C4 RID: 33476
		// (get) Token: 0x0601A1AE RID: 106926 RVA: 0x00942251 File Offset: 0x00940451
		// (set) Token: 0x0601A1AF RID: 106927 RVA: 0x00942259 File Offset: 0x00940459
		public ulong RowsetId { get; set; }

		// Token: 0x170082C5 RID: 33477
		// (get) Token: 0x0601A1B0 RID: 106928 RVA: 0x00942262 File Offset: 0x00940462
		// (set) Token: 0x0601A1B1 RID: 106929 RVA: 0x0094226A File Offset: 0x0094046A
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170082C6 RID: 33478
		// (get) Token: 0x0601A1B2 RID: 106930 RVA: 0x00942273 File Offset: 0x00940473
		// (set) Token: 0x0601A1B3 RID: 106931 RVA: 0x0094227B File Offset: 0x0094047B
		public uint DatabaseId { get; set; }

		// Token: 0x170082C7 RID: 33479
		// (get) Token: 0x0601A1B4 RID: 106932 RVA: 0x00942284 File Offset: 0x00940484
		// (set) Token: 0x0601A1B5 RID: 106933 RVA: 0x0094228C File Offset: 0x0094048C
		public ushort FilegroupId { get; set; }

		// Token: 0x170082C8 RID: 33480
		// (get) Token: 0x0601A1B6 RID: 106934 RVA: 0x00942295 File Offset: 0x00940495
		// (set) Token: 0x0601A1B7 RID: 106935 RVA: 0x0094229D File Offset: 0x0094049D
		public SqlserverSortSubevents EventId { get; set; }

		// Token: 0x170082C9 RID: 33481
		// (get) Token: 0x0601A1B8 RID: 106936 RVA: 0x009422A6 File Offset: 0x009404A6
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_state_change_tracing";
			}
		}

		// Token: 0x0601A1B9 RID: 106937 RVA: 0x009422B0 File Offset: 0x009404B0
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EventId = (SqlserverSortSubevents)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
