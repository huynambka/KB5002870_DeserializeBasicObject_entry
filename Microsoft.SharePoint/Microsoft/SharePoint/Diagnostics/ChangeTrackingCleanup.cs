using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5B RID: 11099
	internal sealed class ChangeTrackingCleanup : SqlExtendedEvent
	{
		// Token: 0x1700879D RID: 34717
		// (get) Token: 0x0601AC29 RID: 109609 RVA: 0x0094D5AD File Offset: 0x0094B7AD
		// (set) Token: 0x0601AC2A RID: 109610 RVA: 0x0094D5B5 File Offset: 0x0094B7B5
		public uint Dbid { get; set; }

		// Token: 0x1700879E RID: 34718
		// (get) Token: 0x0601AC2B RID: 109611 RVA: 0x0094D5BE File Offset: 0x0094B7BE
		// (set) Token: 0x0601AC2C RID: 109612 RVA: 0x0094D5C6 File Offset: 0x0094B7C6
		public int Objid { get; set; }

		// Token: 0x1700879F RID: 34719
		// (get) Token: 0x0601AC2D RID: 109613 RVA: 0x0094D5CF File Offset: 0x0094B7CF
		// (set) Token: 0x0601AC2E RID: 109614 RVA: 0x0094D5D7 File Offset: 0x0094B7D7
		public uint Status { get; set; }

		// Token: 0x170087A0 RID: 34720
		// (get) Token: 0x0601AC2F RID: 109615 RVA: 0x0094D5E0 File Offset: 0x0094B7E0
		// (set) Token: 0x0601AC30 RID: 109616 RVA: 0x0094D5E8 File Offset: 0x0094B7E8
		public SqlserverChangeTrackingStatusId CleanupId { get; set; }

		// Token: 0x170087A1 RID: 34721
		// (get) Token: 0x0601AC31 RID: 109617 RVA: 0x0094D5F1 File Offset: 0x0094B7F1
		// (set) Token: 0x0601AC32 RID: 109618 RVA: 0x0094D5F9 File Offset: 0x0094B7F9
		public string Value { get; set; }

		// Token: 0x170087A2 RID: 34722
		// (get) Token: 0x0601AC33 RID: 109619 RVA: 0x0094D602 File Offset: 0x0094B802
		public override string EventName
		{
			get
			{
				return "sqlserver.change_tracking_cleanup";
			}
		}

		// Token: 0x0601AC34 RID: 109620 RVA: 0x0094D60C File Offset: 0x0094B80C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Dbid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Objid = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CleanupId = (SqlserverChangeTrackingStatusId)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Value = value;
				return;
			default:
				return;
			}
		}
	}
}
