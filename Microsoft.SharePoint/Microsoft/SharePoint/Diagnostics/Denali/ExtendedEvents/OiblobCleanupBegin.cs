using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C9 RID: 10697
	internal sealed class OiblobCleanupBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FF3 RID: 32755
		// (get) Token: 0x06019B82 RID: 105346 RVA: 0x0093BA33 File Offset: 0x00939C33
		// (set) Token: 0x06019B83 RID: 105347 RVA: 0x0093BA3B File Offset: 0x00939C3B
		public ulong DatabaseId { get; set; }

		// Token: 0x17007FF4 RID: 32756
		// (get) Token: 0x06019B84 RID: 105348 RVA: 0x0093BA44 File Offset: 0x00939C44
		// (set) Token: 0x06019B85 RID: 105349 RVA: 0x0093BA4C File Offset: 0x00939C4C
		public ulong OwnerRowset { get; set; }

		// Token: 0x17007FF5 RID: 32757
		// (get) Token: 0x06019B86 RID: 105350 RVA: 0x0093BA55 File Offset: 0x00939C55
		// (set) Token: 0x06019B87 RID: 105351 RVA: 0x0093BA5D File Offset: 0x00939C5D
		public ulong TrackingTableRowset { get; set; }

		// Token: 0x17007FF6 RID: 32758
		// (get) Token: 0x06019B88 RID: 105352 RVA: 0x0093BA66 File Offset: 0x00939C66
		// (set) Token: 0x06019B89 RID: 105353 RVA: 0x0093BA6E File Offset: 0x00939C6E
		public ulong SecondaryRowset { get; set; }

		// Token: 0x17007FF7 RID: 32759
		// (get) Token: 0x06019B8A RID: 105354 RVA: 0x0093BA77 File Offset: 0x00939C77
		public override string EventName
		{
			get
			{
				return "sqlserver.oiblob_cleanup_begin";
			}
		}

		// Token: 0x06019B8B RID: 105355 RVA: 0x0093BA80 File Offset: 0x00939C80
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.OwnerRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TrackingTableRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SecondaryRowset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
