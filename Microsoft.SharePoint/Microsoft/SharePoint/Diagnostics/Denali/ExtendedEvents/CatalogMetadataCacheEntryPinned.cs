using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B5 RID: 10421
	internal sealed class CatalogMetadataCacheEntryPinned : SqlDenaliExtendedEvent
	{
		// Token: 0x1700791B RID: 31003
		// (get) Token: 0x06018CBE RID: 101566 RVA: 0x0092BD71 File Offset: 0x00929F71
		// (set) Token: 0x06018CBF RID: 101567 RVA: 0x0092BD79 File Offset: 0x00929F79
		public ulong Count { get; set; }

		// Token: 0x1700791C RID: 31004
		// (get) Token: 0x06018CC0 RID: 101568 RVA: 0x0092BD82 File Offset: 0x00929F82
		// (set) Token: 0x06018CC1 RID: 101569 RVA: 0x0092BD8A File Offset: 0x00929F8A
		public uint DatabaseId { get; set; }

		// Token: 0x1700791D RID: 31005
		// (get) Token: 0x06018CC2 RID: 101570 RVA: 0x0092BD93 File Offset: 0x00929F93
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_pinned";
			}
		}

		// Token: 0x06018CC3 RID: 101571 RVA: 0x0092BD9C File Offset: 0x00929F9C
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
