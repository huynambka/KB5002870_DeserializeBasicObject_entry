using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291F RID: 10527
	internal sealed class FulltextReorganizeProgress : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B33 RID: 31539
		// (get) Token: 0x06019158 RID: 102744 RVA: 0x00930A5B File Offset: 0x0092EC5B
		// (set) Token: 0x06019159 RID: 102745 RVA: 0x00930A63 File Offset: 0x0092EC63
		public uint DatabaseId { get; set; }

		// Token: 0x17007B34 RID: 31540
		// (get) Token: 0x0601915A RID: 102746 RVA: 0x00930A6C File Offset: 0x0092EC6C
		// (set) Token: 0x0601915B RID: 102747 RVA: 0x00930A74 File Offset: 0x0092EC74
		public uint TableId { get; set; }

		// Token: 0x17007B35 RID: 31541
		// (get) Token: 0x0601915C RID: 102748 RVA: 0x00930A7D File Offset: 0x0092EC7D
		// (set) Token: 0x0601915D RID: 102749 RVA: 0x00930A85 File Offset: 0x0092EC85
		public uint PercentComplete { get; set; }

		// Token: 0x17007B36 RID: 31542
		// (get) Token: 0x0601915E RID: 102750 RVA: 0x00930A8E File Offset: 0x0092EC8E
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_reorganize_progress";
			}
		}

		// Token: 0x0601915F RID: 102751 RVA: 0x00930A98 File Offset: 0x0092EC98
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PercentComplete = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
