using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F8 RID: 10488
	internal sealed class DeadlockMonitorPmoStatus : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A55 RID: 31317
		// (get) Token: 0x06018F75 RID: 102261 RVA: 0x0092EB81 File Offset: 0x0092CD81
		// (set) Token: 0x06018F76 RID: 102262 RVA: 0x0092EB89 File Offset: 0x0092CD89
		public ulong CountCycles { get; set; }

		// Token: 0x17007A56 RID: 31318
		// (get) Token: 0x06018F77 RID: 102263 RVA: 0x0092EB92 File Offset: 0x0092CD92
		// (set) Token: 0x06018F78 RID: 102264 RVA: 0x0092EB9A File Offset: 0x0092CD9A
		public ushort Checkpoint { get; set; }

		// Token: 0x17007A57 RID: 31319
		// (get) Token: 0x06018F79 RID: 102265 RVA: 0x0092EBA3 File Offset: 0x0092CDA3
		// (set) Token: 0x06018F7A RID: 102266 RVA: 0x0092EBAB File Offset: 0x0092CDAB
		public string PmoMark { get; set; }

		// Token: 0x17007A58 RID: 31320
		// (get) Token: 0x06018F7B RID: 102267 RVA: 0x0092EBB4 File Offset: 0x0092CDB4
		// (set) Token: 0x06018F7C RID: 102268 RVA: 0x0092EBBC File Offset: 0x0092CDBC
		public uint PmoPagesAlloc { get; set; }

		// Token: 0x17007A59 RID: 31321
		// (get) Token: 0x06018F7D RID: 102269 RVA: 0x0092EBC5 File Offset: 0x0092CDC5
		// (set) Token: 0x06018F7E RID: 102270 RVA: 0x0092EBCD File Offset: 0x0092CDCD
		public uint RingbufferPmoPagesAlloc { get; set; }

		// Token: 0x17007A5A RID: 31322
		// (get) Token: 0x06018F7F RID: 102271 RVA: 0x0092EBD6 File Offset: 0x0092CDD6
		// (set) Token: 0x06018F80 RID: 102272 RVA: 0x0092EBDE File Offset: 0x0092CDDE
		public uint XmlDeadlockReportPmoPagesAlloc { get; set; }

		// Token: 0x17007A5B RID: 31323
		// (get) Token: 0x06018F81 RID: 102273 RVA: 0x0092EBE7 File Offset: 0x0092CDE7
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_pmo_status";
			}
		}

		// Token: 0x06018F82 RID: 102274 RVA: 0x0092EBF0 File Offset: 0x0092CDF0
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
				this.PmoMark = value;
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
