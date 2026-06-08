using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E9 RID: 10473
	internal sealed class DatabasesBulkInsertThroughput : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A08 RID: 31240
		// (get) Token: 0x06018ECC RID: 102092 RVA: 0x0092DFDF File Offset: 0x0092C1DF
		// (set) Token: 0x06018ECD RID: 102093 RVA: 0x0092DFE7 File Offset: 0x0092C1E7
		public ulong Count { get; set; }

		// Token: 0x17007A09 RID: 31241
		// (get) Token: 0x06018ECE RID: 102094 RVA: 0x0092DFF0 File Offset: 0x0092C1F0
		// (set) Token: 0x06018ECF RID: 102095 RVA: 0x0092DFF8 File Offset: 0x0092C1F8
		public long Increment { get; set; }

		// Token: 0x17007A0A RID: 31242
		// (get) Token: 0x06018ED0 RID: 102096 RVA: 0x0092E001 File Offset: 0x0092C201
		// (set) Token: 0x06018ED1 RID: 102097 RVA: 0x0092E009 File Offset: 0x0092C209
		public uint DatabaseId { get; set; }

		// Token: 0x17007A0B RID: 31243
		// (get) Token: 0x06018ED2 RID: 102098 RVA: 0x0092E012 File Offset: 0x0092C212
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_insert_throughput";
			}
		}

		// Token: 0x06018ED3 RID: 102099 RVA: 0x0092E01C File Offset: 0x0092C21C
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
