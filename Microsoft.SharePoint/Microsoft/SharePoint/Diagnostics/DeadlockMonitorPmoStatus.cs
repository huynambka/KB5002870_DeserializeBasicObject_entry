using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B81 RID: 11137
	internal sealed class DeadlockMonitorPmoStatus : SqlExtendedEvent
	{
		// Token: 0x1700882F RID: 34863
		// (get) Token: 0x0601AD73 RID: 109939 RVA: 0x0094EB79 File Offset: 0x0094CD79
		// (set) Token: 0x0601AD74 RID: 109940 RVA: 0x0094EB81 File Offset: 0x0094CD81
		public ulong CountCycles { get; set; }

		// Token: 0x17008830 RID: 34864
		// (get) Token: 0x0601AD75 RID: 109941 RVA: 0x0094EB8A File Offset: 0x0094CD8A
		// (set) Token: 0x0601AD76 RID: 109942 RVA: 0x0094EB92 File Offset: 0x0094CD92
		public ushort Checkpoint { get; set; }

		// Token: 0x17008831 RID: 34865
		// (get) Token: 0x0601AD77 RID: 109943 RVA: 0x0094EB9B File Offset: 0x0094CD9B
		// (set) Token: 0x0601AD78 RID: 109944 RVA: 0x0094EBA3 File Offset: 0x0094CDA3
		public long PmoMark { get; set; }

		// Token: 0x17008832 RID: 34866
		// (get) Token: 0x0601AD79 RID: 109945 RVA: 0x0094EBAC File Offset: 0x0094CDAC
		// (set) Token: 0x0601AD7A RID: 109946 RVA: 0x0094EBB4 File Offset: 0x0094CDB4
		public uint PmoPagesAlloc { get; set; }

		// Token: 0x17008833 RID: 34867
		// (get) Token: 0x0601AD7B RID: 109947 RVA: 0x0094EBBD File Offset: 0x0094CDBD
		// (set) Token: 0x0601AD7C RID: 109948 RVA: 0x0094EBC5 File Offset: 0x0094CDC5
		public uint RingbufferPmoPagesAlloc { get; set; }

		// Token: 0x17008834 RID: 34868
		// (get) Token: 0x0601AD7D RID: 109949 RVA: 0x0094EBCE File Offset: 0x0094CDCE
		// (set) Token: 0x0601AD7E RID: 109950 RVA: 0x0094EBD6 File Offset: 0x0094CDD6
		public uint XmlDeadlockReportPmoPagesAlloc { get; set; }

		// Token: 0x17008835 RID: 34869
		// (get) Token: 0x0601AD7F RID: 109951 RVA: 0x0094EBDF File Offset: 0x0094CDDF
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_pmo_status";
			}
		}

		// Token: 0x0601AD80 RID: 109952 RVA: 0x0094EBE8 File Offset: 0x0094CDE8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Checkpoint = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PmoMark = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RingbufferPmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.XmlDeadlockReportPmoPagesAlloc = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
