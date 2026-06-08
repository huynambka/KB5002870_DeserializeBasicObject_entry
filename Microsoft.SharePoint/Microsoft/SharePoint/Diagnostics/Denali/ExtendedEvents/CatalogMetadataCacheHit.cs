using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B8 RID: 10424
	internal sealed class CatalogMetadataCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x17007924 RID: 31012
		// (get) Token: 0x06018CD3 RID: 101587 RVA: 0x0092BECD File Offset: 0x0092A0CD
		// (set) Token: 0x06018CD4 RID: 101588 RVA: 0x0092BED5 File Offset: 0x0092A0D5
		public ulong Count { get; set; }

		// Token: 0x17007925 RID: 31013
		// (get) Token: 0x06018CD5 RID: 101589 RVA: 0x0092BEDE File Offset: 0x0092A0DE
		// (set) Token: 0x06018CD6 RID: 101590 RVA: 0x0092BEE6 File Offset: 0x0092A0E6
		public uint DatabaseId { get; set; }

		// Token: 0x17007926 RID: 31014
		// (get) Token: 0x06018CD7 RID: 101591 RVA: 0x0092BEEF File Offset: 0x0092A0EF
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_hit";
			}
		}

		// Token: 0x06018CD8 RID: 101592 RVA: 0x0092BEF8 File Offset: 0x0092A0F8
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
