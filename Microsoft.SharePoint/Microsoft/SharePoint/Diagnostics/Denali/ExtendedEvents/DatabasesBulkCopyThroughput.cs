using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E7 RID: 10471
	internal sealed class DatabasesBulkCopyThroughput : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A00 RID: 31232
		// (get) Token: 0x06018EBA RID: 102074 RVA: 0x0092DEA7 File Offset: 0x0092C0A7
		// (set) Token: 0x06018EBB RID: 102075 RVA: 0x0092DEAF File Offset: 0x0092C0AF
		public ulong Count { get; set; }

		// Token: 0x17007A01 RID: 31233
		// (get) Token: 0x06018EBC RID: 102076 RVA: 0x0092DEB8 File Offset: 0x0092C0B8
		// (set) Token: 0x06018EBD RID: 102077 RVA: 0x0092DEC0 File Offset: 0x0092C0C0
		public long Increment { get; set; }

		// Token: 0x17007A02 RID: 31234
		// (get) Token: 0x06018EBE RID: 102078 RVA: 0x0092DEC9 File Offset: 0x0092C0C9
		// (set) Token: 0x06018EBF RID: 102079 RVA: 0x0092DED1 File Offset: 0x0092C0D1
		public uint DatabaseId { get; set; }

		// Token: 0x17007A03 RID: 31235
		// (get) Token: 0x06018EC0 RID: 102080 RVA: 0x0092DEDA File Offset: 0x0092C0DA
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_copy_throughput";
			}
		}

		// Token: 0x06018EC1 RID: 102081 RVA: 0x0092DEE4 File Offset: 0x0092C0E4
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
