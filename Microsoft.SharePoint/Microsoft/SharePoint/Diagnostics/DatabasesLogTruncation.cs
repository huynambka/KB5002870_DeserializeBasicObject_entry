using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7D RID: 11133
	internal sealed class DatabasesLogTruncation : SqlExtendedEvent
	{
		// Token: 0x17008806 RID: 34822
		// (get) Token: 0x0601AD1D RID: 109853 RVA: 0x0094E541 File Offset: 0x0094C741
		// (set) Token: 0x0601AD1E RID: 109854 RVA: 0x0094E549 File Offset: 0x0094C749
		public ulong Count { get; set; }

		// Token: 0x17008807 RID: 34823
		// (get) Token: 0x0601AD1F RID: 109855 RVA: 0x0094E552 File Offset: 0x0094C752
		// (set) Token: 0x0601AD20 RID: 109856 RVA: 0x0094E55A File Offset: 0x0094C75A
		public ushort DatabaseId { get; set; }

		// Token: 0x17008808 RID: 34824
		// (get) Token: 0x0601AD21 RID: 109857 RVA: 0x0094E563 File Offset: 0x0094C763
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_truncation";
			}
		}

		// Token: 0x0601AD22 RID: 109858 RVA: 0x0094E56C File Offset: 0x0094C76C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
