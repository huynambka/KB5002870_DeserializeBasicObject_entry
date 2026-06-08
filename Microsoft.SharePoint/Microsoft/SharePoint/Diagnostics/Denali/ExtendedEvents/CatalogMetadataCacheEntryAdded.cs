using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B4 RID: 10420
	internal sealed class CatalogMetadataCacheEntryAdded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007918 RID: 31000
		// (get) Token: 0x06018CB7 RID: 101559 RVA: 0x0092BCFF File Offset: 0x00929EFF
		// (set) Token: 0x06018CB8 RID: 101560 RVA: 0x0092BD07 File Offset: 0x00929F07
		public ulong Count { get; set; }

		// Token: 0x17007919 RID: 31001
		// (get) Token: 0x06018CB9 RID: 101561 RVA: 0x0092BD10 File Offset: 0x00929F10
		// (set) Token: 0x06018CBA RID: 101562 RVA: 0x0092BD18 File Offset: 0x00929F18
		public uint DatabaseId { get; set; }

		// Token: 0x1700791A RID: 31002
		// (get) Token: 0x06018CBB RID: 101563 RVA: 0x0092BD21 File Offset: 0x00929F21
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_added";
			}
		}

		// Token: 0x06018CBC RID: 101564 RVA: 0x0092BD28 File Offset: 0x00929F28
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
