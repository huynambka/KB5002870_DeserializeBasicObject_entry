using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B56 RID: 11094
	internal sealed class CatalogMetadataCacheEntryRemoved : SqlExtendedEvent
	{
		// Token: 0x17008774 RID: 34676
		// (get) Token: 0x0601ABD2 RID: 109522 RVA: 0x0094CFD9 File Offset: 0x0094B1D9
		// (set) Token: 0x0601ABD3 RID: 109523 RVA: 0x0094CFE1 File Offset: 0x0094B1E1
		public ulong Count { get; set; }

		// Token: 0x17008775 RID: 34677
		// (get) Token: 0x0601ABD4 RID: 109524 RVA: 0x0094CFEA File Offset: 0x0094B1EA
		// (set) Token: 0x0601ABD5 RID: 109525 RVA: 0x0094CFF2 File Offset: 0x0094B1F2
		public ushort DatabaseId { get; set; }

		// Token: 0x17008776 RID: 34678
		// (get) Token: 0x0601ABD6 RID: 109526 RVA: 0x0094CFFB File Offset: 0x0094B1FB
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_removed";
			}
		}

		// Token: 0x0601ABD7 RID: 109527 RVA: 0x0094D004 File Offset: 0x0094B204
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
