using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028EB RID: 10475
	internal sealed class DatabasesDbccLogicalScan : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A0F RID: 31247
		// (get) Token: 0x06018EDC RID: 102108 RVA: 0x0092E0ED File Offset: 0x0092C2ED
		// (set) Token: 0x06018EDD RID: 102109 RVA: 0x0092E0F5 File Offset: 0x0092C2F5
		public ulong Count { get; set; }

		// Token: 0x17007A10 RID: 31248
		// (get) Token: 0x06018EDE RID: 102110 RVA: 0x0092E0FE File Offset: 0x0092C2FE
		// (set) Token: 0x06018EDF RID: 102111 RVA: 0x0092E106 File Offset: 0x0092C306
		public long Increment { get; set; }

		// Token: 0x17007A11 RID: 31249
		// (get) Token: 0x06018EE0 RID: 102112 RVA: 0x0092E10F File Offset: 0x0092C30F
		// (set) Token: 0x06018EE1 RID: 102113 RVA: 0x0092E117 File Offset: 0x0092C317
		public uint DatabaseId { get; set; }

		// Token: 0x17007A12 RID: 31250
		// (get) Token: 0x06018EE2 RID: 102114 RVA: 0x0092E120 File Offset: 0x0092C320
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_dbcc_logical_scan";
			}
		}

		// Token: 0x06018EE3 RID: 102115 RVA: 0x0092E128 File Offset: 0x0092C328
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
