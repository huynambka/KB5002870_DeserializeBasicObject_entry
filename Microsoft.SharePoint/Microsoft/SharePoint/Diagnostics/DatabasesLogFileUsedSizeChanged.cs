using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B78 RID: 11128
	internal sealed class DatabasesLogFileUsedSizeChanged : SqlExtendedEvent
	{
		// Token: 0x170087F7 RID: 34807
		// (get) Token: 0x0601ACFA RID: 109818 RVA: 0x0094E2FF File Offset: 0x0094C4FF
		// (set) Token: 0x0601ACFB RID: 109819 RVA: 0x0094E307 File Offset: 0x0094C507
		public ulong Count { get; set; }

		// Token: 0x170087F8 RID: 34808
		// (get) Token: 0x0601ACFC RID: 109820 RVA: 0x0094E310 File Offset: 0x0094C510
		// (set) Token: 0x0601ACFD RID: 109821 RVA: 0x0094E318 File Offset: 0x0094C518
		public ushort DatabaseId { get; set; }

		// Token: 0x170087F9 RID: 34809
		// (get) Token: 0x0601ACFE RID: 109822 RVA: 0x0094E321 File Offset: 0x0094C521
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_file_used_size_changed";
			}
		}

		// Token: 0x0601ACFF RID: 109823 RVA: 0x0094E328 File Offset: 0x0094C528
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
