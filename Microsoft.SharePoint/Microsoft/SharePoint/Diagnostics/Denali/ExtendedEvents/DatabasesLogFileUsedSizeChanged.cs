using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028EF RID: 10479
	internal sealed class DatabasesLogFileUsedSizeChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A1D RID: 31261
		// (get) Token: 0x06018EFC RID: 102140 RVA: 0x0092E307 File Offset: 0x0092C507
		// (set) Token: 0x06018EFD RID: 102141 RVA: 0x0092E30F File Offset: 0x0092C50F
		public ulong Count { get; set; }

		// Token: 0x17007A1E RID: 31262
		// (get) Token: 0x06018EFE RID: 102142 RVA: 0x0092E318 File Offset: 0x0092C518
		// (set) Token: 0x06018EFF RID: 102143 RVA: 0x0092E320 File Offset: 0x0092C520
		public uint DatabaseId { get; set; }

		// Token: 0x17007A1F RID: 31263
		// (get) Token: 0x06018F00 RID: 102144 RVA: 0x0092E329 File Offset: 0x0092C529
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_file_used_size_changed";
			}
		}

		// Token: 0x06018F01 RID: 102145 RVA: 0x0092E330 File Offset: 0x0092C530
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
