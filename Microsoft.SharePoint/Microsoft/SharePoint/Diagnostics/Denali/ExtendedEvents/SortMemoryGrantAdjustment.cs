using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A52 RID: 10834
	internal sealed class SortMemoryGrantAdjustment : SqlDenaliExtendedEvent
	{
		// Token: 0x170082BB RID: 33467
		// (get) Token: 0x0601A19B RID: 106907 RVA: 0x009420F5 File Offset: 0x009402F5
		// (set) Token: 0x0601A19C RID: 106908 RVA: 0x009420FD File Offset: 0x009402FD
		public ulong RowsetId { get; set; }

		// Token: 0x170082BC RID: 33468
		// (get) Token: 0x0601A19D RID: 106909 RVA: 0x00942106 File Offset: 0x00940306
		// (set) Token: 0x0601A19E RID: 106910 RVA: 0x0094210E File Offset: 0x0094030E
		public ulong AllocationUnitId { get; set; }

		// Token: 0x170082BD RID: 33469
		// (get) Token: 0x0601A19F RID: 106911 RVA: 0x00942117 File Offset: 0x00940317
		// (set) Token: 0x0601A1A0 RID: 106912 RVA: 0x0094211F File Offset: 0x0094031F
		public uint DatabaseId { get; set; }

		// Token: 0x170082BE RID: 33470
		// (get) Token: 0x0601A1A1 RID: 106913 RVA: 0x00942128 File Offset: 0x00940328
		// (set) Token: 0x0601A1A2 RID: 106914 RVA: 0x00942130 File Offset: 0x00940330
		public ushort FilegroupId { get; set; }

		// Token: 0x170082BF RID: 33471
		// (get) Token: 0x0601A1A3 RID: 106915 RVA: 0x00942139 File Offset: 0x00940339
		// (set) Token: 0x0601A1A4 RID: 106916 RVA: 0x00942141 File Offset: 0x00940341
		public uint PreviousGrantInPages { get; set; }

		// Token: 0x170082C0 RID: 33472
		// (get) Token: 0x0601A1A5 RID: 106917 RVA: 0x0094214A File Offset: 0x0094034A
		// (set) Token: 0x0601A1A6 RID: 106918 RVA: 0x00942152 File Offset: 0x00940352
		public uint RequestedGrantInPages { get; set; }

		// Token: 0x170082C1 RID: 33473
		// (get) Token: 0x0601A1A7 RID: 106919 RVA: 0x0094215B File Offset: 0x0094035B
		// (set) Token: 0x0601A1A8 RID: 106920 RVA: 0x00942163 File Offset: 0x00940363
		public uint GrantDeltaInPages { get; set; }

		// Token: 0x170082C2 RID: 33474
		// (get) Token: 0x0601A1A9 RID: 106921 RVA: 0x0094216C File Offset: 0x0094036C
		// (set) Token: 0x0601A1AA RID: 106922 RVA: 0x00942174 File Offset: 0x00940374
		public uint NewGrantInPages { get; set; }

		// Token: 0x170082C3 RID: 33475
		// (get) Token: 0x0601A1AB RID: 106923 RVA: 0x0094217D File Offset: 0x0094037D
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_memory_grant_adjustment";
			}
		}

		// Token: 0x0601A1AC RID: 106924 RVA: 0x00942184 File Offset: 0x00940384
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
