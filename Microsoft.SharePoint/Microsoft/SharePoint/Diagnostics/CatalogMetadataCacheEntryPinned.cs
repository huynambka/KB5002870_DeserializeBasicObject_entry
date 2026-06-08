using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B55 RID: 11093
	internal sealed class CatalogMetadataCacheEntryPinned : SqlExtendedEvent
	{
		// Token: 0x17008771 RID: 34673
		// (get) Token: 0x0601ABCB RID: 109515 RVA: 0x0094CF65 File Offset: 0x0094B165
		// (set) Token: 0x0601ABCC RID: 109516 RVA: 0x0094CF6D File Offset: 0x0094B16D
		public ulong Count { get; set; }

		// Token: 0x17008772 RID: 34674
		// (get) Token: 0x0601ABCD RID: 109517 RVA: 0x0094CF76 File Offset: 0x0094B176
		// (set) Token: 0x0601ABCE RID: 109518 RVA: 0x0094CF7E File Offset: 0x0094B17E
		public ushort DatabaseId { get; set; }

		// Token: 0x17008773 RID: 34675
		// (get) Token: 0x0601ABCF RID: 109519 RVA: 0x0094CF87 File Offset: 0x0094B187
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_pinned";
			}
		}

		// Token: 0x0601ABD0 RID: 109520 RVA: 0x0094CF90 File Offset: 0x0094B190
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
