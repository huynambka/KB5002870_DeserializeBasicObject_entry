using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B7 RID: 10423
	internal sealed class CatalogMetadataCacheEntryUnpinned : SqlDenaliExtendedEvent
	{
		// Token: 0x17007921 RID: 31009
		// (get) Token: 0x06018CCC RID: 101580 RVA: 0x0092BE59 File Offset: 0x0092A059
		// (set) Token: 0x06018CCD RID: 101581 RVA: 0x0092BE61 File Offset: 0x0092A061
		public ulong Count { get; set; }

		// Token: 0x17007922 RID: 31010
		// (get) Token: 0x06018CCE RID: 101582 RVA: 0x0092BE6A File Offset: 0x0092A06A
		// (set) Token: 0x06018CCF RID: 101583 RVA: 0x0092BE72 File Offset: 0x0092A072
		public uint DatabaseId { get; set; }

		// Token: 0x17007923 RID: 31011
		// (get) Token: 0x06018CD0 RID: 101584 RVA: 0x0092BE7B File Offset: 0x0092A07B
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_unpinned";
			}
		}

		// Token: 0x06018CD1 RID: 101585 RVA: 0x0092BE84 File Offset: 0x0092A084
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
