using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002962 RID: 10594
	internal sealed class HadrScanState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CDB RID: 31963
		// (get) Token: 0x060194EB RID: 103659 RVA: 0x00934681 File Offset: 0x00932881
		// (set) Token: 0x060194EC RID: 103660 RVA: 0x00934689 File Offset: 0x00932889
		public bool Success { get; set; }

		// Token: 0x17007CDC RID: 31964
		// (get) Token: 0x060194ED RID: 103661 RVA: 0x00934692 File Offset: 0x00932892
		// (set) Token: 0x060194EE RID: 103662 RVA: 0x0093469A File Offset: 0x0093289A
		public SqlserverHadrDbrScanState CurrentState { get; set; }

		// Token: 0x17007CDD RID: 31965
		// (get) Token: 0x060194EF RID: 103663 RVA: 0x009346A3 File Offset: 0x009328A3
		// (set) Token: 0x060194F0 RID: 103664 RVA: 0x009346AB File Offset: 0x009328AB
		public SqlserverHadrDbrScanState TargetState { get; set; }

		// Token: 0x17007CDE RID: 31966
		// (get) Token: 0x060194F1 RID: 103665 RVA: 0x009346B4 File Offset: 0x009328B4
		// (set) Token: 0x060194F2 RID: 103666 RVA: 0x009346BC File Offset: 0x009328BC
		public Guid HadrDatabaseId { get; set; }

		// Token: 0x17007CDF RID: 31967
		// (get) Token: 0x060194F3 RID: 103667 RVA: 0x009346C5 File Offset: 0x009328C5
		// (set) Token: 0x060194F4 RID: 103668 RVA: 0x009346CD File Offset: 0x009328CD
		public Guid AvailabilityReplicaId { get; set; }

		// Token: 0x17007CE0 RID: 31968
		// (get) Token: 0x060194F5 RID: 103669 RVA: 0x009346D6 File Offset: 0x009328D6
		// (set) Token: 0x060194F6 RID: 103670 RVA: 0x009346DE File Offset: 0x009328DE
		public string AvailabilityGroupResourceId { get; set; }

		// Token: 0x17007CE1 RID: 31969
		// (get) Token: 0x060194F7 RID: 103671 RVA: 0x009346E7 File Offset: 0x009328E7
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_scan_state";
			}
		}

		// Token: 0x060194F8 RID: 103672 RVA: 0x009346F0 File Offset: 0x009328F0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CurrentState = (SqlserverHadrDbrScanState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TargetState = (SqlserverHadrDbrScanState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.HadrDatabaseId = Guid.Parse(value);
				return;
			case 4:
				this.AvailabilityReplicaId = Guid.Parse(value);
				return;
			case 5:
				this.AvailabilityGroupResourceId = value;
				return;
			default:
				return;
			}
		}
	}
}
