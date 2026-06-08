using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B77 RID: 11127
	internal sealed class DatabasesLogFileSizeChanged : SqlExtendedEvent
	{
		// Token: 0x170087F3 RID: 34803
		// (get) Token: 0x0601ACF1 RID: 109809 RVA: 0x0094E265 File Offset: 0x0094C465
		// (set) Token: 0x0601ACF2 RID: 109810 RVA: 0x0094E26D File Offset: 0x0094C46D
		public ulong Count { get; set; }

		// Token: 0x170087F4 RID: 34804
		// (get) Token: 0x0601ACF3 RID: 109811 RVA: 0x0094E276 File Offset: 0x0094C476
		// (set) Token: 0x0601ACF4 RID: 109812 RVA: 0x0094E27E File Offset: 0x0094C47E
		public long Increment { get; set; }

		// Token: 0x170087F5 RID: 34805
		// (get) Token: 0x0601ACF5 RID: 109813 RVA: 0x0094E287 File Offset: 0x0094C487
		// (set) Token: 0x0601ACF6 RID: 109814 RVA: 0x0094E28F File Offset: 0x0094C48F
		public ushort DatabaseId { get; set; }

		// Token: 0x170087F6 RID: 34806
		// (get) Token: 0x0601ACF7 RID: 109815 RVA: 0x0094E298 File Offset: 0x0094C498
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_file_size_changed";
			}
		}

		// Token: 0x0601ACF8 RID: 109816 RVA: 0x0094E2A0 File Offset: 0x0094C4A0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
