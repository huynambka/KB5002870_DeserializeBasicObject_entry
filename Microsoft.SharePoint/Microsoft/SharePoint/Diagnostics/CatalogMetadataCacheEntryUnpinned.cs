using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B57 RID: 11095
	internal sealed class CatalogMetadataCacheEntryUnpinned : SqlExtendedEvent
	{
		// Token: 0x17008777 RID: 34679
		// (get) Token: 0x0601ABD9 RID: 109529 RVA: 0x0094D04D File Offset: 0x0094B24D
		// (set) Token: 0x0601ABDA RID: 109530 RVA: 0x0094D055 File Offset: 0x0094B255
		public ulong Count { get; set; }

		// Token: 0x17008778 RID: 34680
		// (get) Token: 0x0601ABDB RID: 109531 RVA: 0x0094D05E File Offset: 0x0094B25E
		// (set) Token: 0x0601ABDC RID: 109532 RVA: 0x0094D066 File Offset: 0x0094B266
		public ushort DatabaseId { get; set; }

		// Token: 0x17008779 RID: 34681
		// (get) Token: 0x0601ABDD RID: 109533 RVA: 0x0094D06F File Offset: 0x0094B26F
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_unpinned";
			}
		}

		// Token: 0x0601ABDE RID: 109534 RVA: 0x0094D078 File Offset: 0x0094B278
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
