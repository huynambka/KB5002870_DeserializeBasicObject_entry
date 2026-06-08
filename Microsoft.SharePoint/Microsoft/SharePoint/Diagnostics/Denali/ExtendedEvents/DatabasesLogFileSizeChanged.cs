using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028EE RID: 10478
	internal sealed class DatabasesLogFileSizeChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A19 RID: 31257
		// (get) Token: 0x06018EF3 RID: 102131 RVA: 0x0092E26D File Offset: 0x0092C46D
		// (set) Token: 0x06018EF4 RID: 102132 RVA: 0x0092E275 File Offset: 0x0092C475
		public ulong Count { get; set; }

		// Token: 0x17007A1A RID: 31258
		// (get) Token: 0x06018EF5 RID: 102133 RVA: 0x0092E27E File Offset: 0x0092C47E
		// (set) Token: 0x06018EF6 RID: 102134 RVA: 0x0092E286 File Offset: 0x0092C486
		public long Increment { get; set; }

		// Token: 0x17007A1B RID: 31259
		// (get) Token: 0x06018EF7 RID: 102135 RVA: 0x0092E28F File Offset: 0x0092C48F
		// (set) Token: 0x06018EF8 RID: 102136 RVA: 0x0092E297 File Offset: 0x0092C497
		public ushort DatabaseId { get; set; }

		// Token: 0x17007A1C RID: 31260
		// (get) Token: 0x06018EF9 RID: 102137 RVA: 0x0092E2A0 File Offset: 0x0092C4A0
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_file_size_changed";
			}
		}

		// Token: 0x06018EFA RID: 102138 RVA: 0x0092E2A8 File Offset: 0x0092C4A8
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
