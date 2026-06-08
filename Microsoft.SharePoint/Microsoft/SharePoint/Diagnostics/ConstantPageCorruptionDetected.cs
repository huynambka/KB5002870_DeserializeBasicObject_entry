using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5E RID: 11102
	internal sealed class ConstantPageCorruptionDetected : SqlExtendedEvent
	{
		// Token: 0x170087A7 RID: 34727
		// (get) Token: 0x0601AC40 RID: 109632 RVA: 0x0094D71D File Offset: 0x0094B91D
		// (set) Token: 0x0601AC41 RID: 109633 RVA: 0x0094D725 File Offset: 0x0094B925
		public ushort DatabaseId { get; set; }

		// Token: 0x170087A8 RID: 34728
		// (get) Token: 0x0601AC42 RID: 109634 RVA: 0x0094D72E File Offset: 0x0094B92E
		// (set) Token: 0x0601AC43 RID: 109635 RVA: 0x0094D736 File Offset: 0x0094B936
		public ushort FileId { get; set; }

		// Token: 0x170087A9 RID: 34729
		// (get) Token: 0x0601AC44 RID: 109636 RVA: 0x0094D73F File Offset: 0x0094B93F
		// (set) Token: 0x0601AC45 RID: 109637 RVA: 0x0094D747 File Offset: 0x0094B947
		public uint PageId { get; set; }

		// Token: 0x170087AA RID: 34730
		// (get) Token: 0x0601AC46 RID: 109638 RVA: 0x0094D750 File Offset: 0x0094B950
		// (set) Token: 0x0601AC47 RID: 109639 RVA: 0x0094D758 File Offset: 0x0094B958
		public string FilePath { get; set; }

		// Token: 0x170087AB RID: 34731
		// (get) Token: 0x0601AC48 RID: 109640 RVA: 0x0094D761 File Offset: 0x0094B961
		public override string EventName
		{
			get
			{
				return "sqlserver.constant_page_corruption_detected";
			}
		}

		// Token: 0x0601AC49 RID: 109641 RVA: 0x0094D768 File Offset: 0x0094B968
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
