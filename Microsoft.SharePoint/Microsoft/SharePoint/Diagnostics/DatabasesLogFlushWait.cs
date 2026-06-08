using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7A RID: 11130
	internal sealed class DatabasesLogFlushWait : SqlExtendedEvent
	{
		// Token: 0x170087FD RID: 34813
		// (get) Token: 0x0601AD08 RID: 109832 RVA: 0x0094E3E5 File Offset: 0x0094C5E5
		// (set) Token: 0x0601AD09 RID: 109833 RVA: 0x0094E3ED File Offset: 0x0094C5ED
		public ulong Count { get; set; }

		// Token: 0x170087FE RID: 34814
		// (get) Token: 0x0601AD0A RID: 109834 RVA: 0x0094E3F6 File Offset: 0x0094C5F6
		// (set) Token: 0x0601AD0B RID: 109835 RVA: 0x0094E3FE File Offset: 0x0094C5FE
		public ushort DatabaseId { get; set; }

		// Token: 0x170087FF RID: 34815
		// (get) Token: 0x0601AD0C RID: 109836 RVA: 0x0094E407 File Offset: 0x0094C607
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_flush_wait";
			}
		}

		// Token: 0x0601AD0D RID: 109837 RVA: 0x0094E410 File Offset: 0x0094C610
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
