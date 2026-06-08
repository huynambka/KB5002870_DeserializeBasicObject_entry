using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002985 RID: 10629
	internal sealed class IoaffScanWorkerStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DB9 RID: 32185
		// (get) Token: 0x060196CA RID: 104138 RVA: 0x009366FD File Offset: 0x009348FD
		// (set) Token: 0x060196CB RID: 104139 RVA: 0x00936705 File Offset: 0x00934905
		public ulong Timestamp { get; set; }

		// Token: 0x17007DBA RID: 32186
		// (get) Token: 0x060196CC RID: 104140 RVA: 0x0093670E File Offset: 0x0093490E
		// (set) Token: 0x060196CD RID: 104141 RVA: 0x00936716 File Offset: 0x00934916
		public string RangeGenerator { get; set; }

		// Token: 0x17007DBB RID: 32187
		// (get) Token: 0x060196CE RID: 104142 RVA: 0x0093671F File Offset: 0x0093491F
		// (set) Token: 0x060196CF RID: 104143 RVA: 0x00936727 File Offset: 0x00934927
		public string Worker { get; set; }

		// Token: 0x17007DBC RID: 32188
		// (get) Token: 0x060196D0 RID: 104144 RVA: 0x00936730 File Offset: 0x00934930
		// (set) Token: 0x060196D1 RID: 104145 RVA: 0x00936738 File Offset: 0x00934938
		public uint WorkerId { get; set; }

		// Token: 0x17007DBD RID: 32189
		// (get) Token: 0x060196D2 RID: 104146 RVA: 0x00936741 File Offset: 0x00934941
		// (set) Token: 0x060196D3 RID: 104147 RVA: 0x00936749 File Offset: 0x00934949
		public uint SchedulerId { get; set; }

		// Token: 0x17007DBE RID: 32190
		// (get) Token: 0x060196D4 RID: 104148 RVA: 0x00936752 File Offset: 0x00934952
		// (set) Token: 0x060196D5 RID: 104149 RVA: 0x0093675A File Offset: 0x0093495A
		public uint NodeId { get; set; }

		// Token: 0x17007DBF RID: 32191
		// (get) Token: 0x060196D6 RID: 104150 RVA: 0x00936763 File Offset: 0x00934963
		public override string EventName
		{
			get
			{
				return "sqlserver.ioaff_scan_worker_start";
			}
		}

		// Token: 0x060196D7 RID: 104151 RVA: 0x0093676C File Offset: 0x0093496C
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
				this.Worker = value;
				return;
			case 3:
				this.WorkerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SchedulerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
