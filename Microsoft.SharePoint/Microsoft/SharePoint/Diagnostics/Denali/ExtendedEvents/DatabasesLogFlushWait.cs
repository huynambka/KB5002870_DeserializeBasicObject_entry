using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F1 RID: 10481
	internal sealed class DatabasesLogFlushWait : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A23 RID: 31267
		// (get) Token: 0x06018F0A RID: 102154 RVA: 0x0092E3ED File Offset: 0x0092C5ED
		// (set) Token: 0x06018F0B RID: 102155 RVA: 0x0092E3F5 File Offset: 0x0092C5F5
		public ulong Count { get; set; }

		// Token: 0x17007A24 RID: 31268
		// (get) Token: 0x06018F0C RID: 102156 RVA: 0x0092E3FE File Offset: 0x0092C5FE
		// (set) Token: 0x06018F0D RID: 102157 RVA: 0x0092E406 File Offset: 0x0092C606
		public uint DatabaseId { get; set; }

		// Token: 0x17007A25 RID: 31269
		// (get) Token: 0x06018F0E RID: 102158 RVA: 0x0092E40F File Offset: 0x0092C60F
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_flush_wait";
			}
		}

		// Token: 0x06018F0F RID: 102159 RVA: 0x0092E418 File Offset: 0x0092C618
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
