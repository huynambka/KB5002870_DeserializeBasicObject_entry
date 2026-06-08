using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002980 RID: 10624
	internal sealed class IndexBuildExtentsAllocation : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D82 RID: 32130
		// (get) Token: 0x06019657 RID: 104023 RVA: 0x00935ECB File Offset: 0x009340CB
		// (set) Token: 0x06019658 RID: 104024 RVA: 0x00935ED3 File Offset: 0x009340D3
		public uint ThreadInternalId { get; set; }

		// Token: 0x17007D83 RID: 32131
		// (get) Token: 0x06019659 RID: 104025 RVA: 0x00935EDC File Offset: 0x009340DC
		// (set) Token: 0x0601965A RID: 104026 RVA: 0x00935EE4 File Offset: 0x009340E4
		public uint FileId { get; set; }

		// Token: 0x17007D84 RID: 32132
		// (get) Token: 0x0601965B RID: 104027 RVA: 0x00935EED File Offset: 0x009340ED
		// (set) Token: 0x0601965C RID: 104028 RVA: 0x00935EF5 File Offset: 0x009340F5
		public uint ExtentsNumber { get; set; }

		// Token: 0x17007D85 RID: 32133
		// (get) Token: 0x0601965D RID: 104029 RVA: 0x00935EFE File Offset: 0x009340FE
		// (set) Token: 0x0601965E RID: 104030 RVA: 0x00935F06 File Offset: 0x00934106
		public uint BreaksNumber { get; set; }

		// Token: 0x17007D86 RID: 32134
		// (get) Token: 0x0601965F RID: 104031 RVA: 0x00935F0F File Offset: 0x0093410F
		// (set) Token: 0x06019660 RID: 104032 RVA: 0x00935F17 File Offset: 0x00934117
		public uint FirstExtentId { get; set; }

		// Token: 0x17007D87 RID: 32135
		// (get) Token: 0x06019661 RID: 104033 RVA: 0x00935F20 File Offset: 0x00934120
		public override string EventName
		{
			get
			{
				return "sqlserver.index_build_extents_allocation";
			}
		}

		// Token: 0x06019662 RID: 104034 RVA: 0x00935F28 File Offset: 0x00934128
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ThreadInternalId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ExtentsNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.BreaksNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FirstExtentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
