using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B54 RID: 11092
	internal sealed class CatalogMetadataCacheEntryAdded : SqlExtendedEvent
	{
		// Token: 0x1700876E RID: 34670
		// (get) Token: 0x0601ABC4 RID: 109508 RVA: 0x0094CEF2 File Offset: 0x0094B0F2
		// (set) Token: 0x0601ABC5 RID: 109509 RVA: 0x0094CEFA File Offset: 0x0094B0FA
		public ulong Count { get; set; }

		// Token: 0x1700876F RID: 34671
		// (get) Token: 0x0601ABC6 RID: 109510 RVA: 0x0094CF03 File Offset: 0x0094B103
		// (set) Token: 0x0601ABC7 RID: 109511 RVA: 0x0094CF0B File Offset: 0x0094B10B
		public ushort DatabaseId { get; set; }

		// Token: 0x17008770 RID: 34672
		// (get) Token: 0x0601ABC8 RID: 109512 RVA: 0x0094CF14 File Offset: 0x0094B114
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_added";
			}
		}

		// Token: 0x0601ABC9 RID: 109513 RVA: 0x0094CF1C File Offset: 0x0094B11C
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
