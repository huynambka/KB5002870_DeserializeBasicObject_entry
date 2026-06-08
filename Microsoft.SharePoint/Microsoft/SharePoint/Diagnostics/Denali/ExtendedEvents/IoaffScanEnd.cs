using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002982 RID: 10626
	internal sealed class IoaffScanEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D9A RID: 32154
		// (get) Token: 0x06019689 RID: 104073 RVA: 0x00936265 File Offset: 0x00934465
		// (set) Token: 0x0601968A RID: 104074 RVA: 0x0093626D File Offset: 0x0093446D
		public ulong Timestamp { get; set; }

		// Token: 0x17007D9B RID: 32155
		// (get) Token: 0x0601968B RID: 104075 RVA: 0x00936276 File Offset: 0x00934476
		// (set) Token: 0x0601968C RID: 104076 RVA: 0x0093627E File Offset: 0x0093447E
		public string RangeGenerator { get; set; }

		// Token: 0x17007D9C RID: 32156
		// (get) Token: 0x0601968D RID: 104077 RVA: 0x00936287 File Offset: 0x00934487
		// (set) Token: 0x0601968E RID: 104078 RVA: 0x0093628F File Offset: 0x0093448F
		public uint RangesTotal { get; set; }

		// Token: 0x17007D9D RID: 32157
		// (get) Token: 0x0601968F RID: 104079 RVA: 0x00936298 File Offset: 0x00934498
		// (set) Token: 0x06019690 RID: 104080 RVA: 0x009362A0 File Offset: 0x009344A0
		public ulong PagesTotal { get; set; }

		// Token: 0x17007D9E RID: 32158
		// (get) Token: 0x06019691 RID: 104081 RVA: 0x009362A9 File Offset: 0x009344A9
		// (set) Token: 0x06019692 RID: 104082 RVA: 0x009362B1 File Offset: 0x009344B1
		public ulong UpperLevelPagesTotal { get; set; }

		// Token: 0x17007D9F RID: 32159
		// (get) Token: 0x06019693 RID: 104083 RVA: 0x009362BA File Offset: 0x009344BA
		// (set) Token: 0x06019694 RID: 104084 RVA: 0x009362C2 File Offset: 0x009344C2
		public ulong TotalTimeMs { get; set; }

		// Token: 0x17007DA0 RID: 32160
		// (get) Token: 0x06019695 RID: 104085 RVA: 0x009362CB File Offset: 0x009344CB
		public override string EventName
		{
			get
			{
				return "sqlserver.ioaff_scan_end";
			}
		}

		// Token: 0x06019696 RID: 104086 RVA: 0x009362D4 File Offset: 0x009344D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RangeGenerator = value;
				return;
			case 2:
				this.RangesTotal = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PagesTotal = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UpperLevelPagesTotal = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalTimeMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
