using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B6 RID: 10422
	internal sealed class CatalogMetadataCacheEntryRemoved : SqlDenaliExtendedEvent
	{
		// Token: 0x1700791E RID: 31006
		// (get) Token: 0x06018CC5 RID: 101573 RVA: 0x0092BDE5 File Offset: 0x00929FE5
		// (set) Token: 0x06018CC6 RID: 101574 RVA: 0x0092BDED File Offset: 0x00929FED
		public ulong Count { get; set; }

		// Token: 0x1700791F RID: 31007
		// (get) Token: 0x06018CC7 RID: 101575 RVA: 0x0092BDF6 File Offset: 0x00929FF6
		// (set) Token: 0x06018CC8 RID: 101576 RVA: 0x0092BDFE File Offset: 0x00929FFE
		public uint DatabaseId { get; set; }

		// Token: 0x17007920 RID: 31008
		// (get) Token: 0x06018CC9 RID: 101577 RVA: 0x0092BE07 File Offset: 0x0092A007
		public override string EventName
		{
			get
			{
				return "sqlserver.catalog_metadata_cache_entry_removed";
			}
		}

		// Token: 0x06018CCA RID: 101578 RVA: 0x0092BE10 File Offset: 0x0092A010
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
