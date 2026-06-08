using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B58 RID: 11096
	internal sealed class CatalogMetadataCacheHit : SqlExtendedEvent
	{
		// Token: 0x1700877A RID: 34682
		// (get) Token: 0x0601ABE0 RID: 109536 RVA: 0x0094D0C1 File Offset: 0x0094B2C1
		// (set) Token: 0x0601ABE1 RID: 109537 RVA: 0x0094D0C9 File Offset: 0x0094B2C9
		public ulong Count { get; set; }

		// Token: 0x1700877B RID: 34683
		// (get) Token: 0x0601ABE2 RID: 109538 RVA: 0x0094D0D2 File Offset: 0x0094B2D2
		// (set) Token: 0x0601ABE3 RID: 109539 RVA: 0x0094D0DA File Offset: 0x0094B2DA
		public ushort DatabaseId { get; set; }

		// Token: 0x1700877C RID: 34684
		// (get) Token: 0x0601ABE4 RID: 109540 RVA: 0x0094D0E3 File Offset: 0x0094B2E3
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_hit";
			}
		}

		// Token: 0x0601ABE5 RID: 109541 RVA: 0x0094D0EC File Offset: 0x0094B2EC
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
