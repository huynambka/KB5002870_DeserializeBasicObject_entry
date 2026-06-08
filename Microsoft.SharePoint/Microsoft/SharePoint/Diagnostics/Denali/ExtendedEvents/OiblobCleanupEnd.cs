using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029CA RID: 10698
	internal sealed class OiblobCleanupEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FF8 RID: 32760
		// (get) Token: 0x06019B8D RID: 105357 RVA: 0x0093BAF5 File Offset: 0x00939CF5
		// (set) Token: 0x06019B8E RID: 105358 RVA: 0x0093BAFD File Offset: 0x00939CFD
		public ulong DatabaseId { get; set; }

		// Token: 0x17007FF9 RID: 32761
		// (get) Token: 0x06019B8F RID: 105359 RVA: 0x0093BB06 File Offset: 0x00939D06
		// (set) Token: 0x06019B90 RID: 105360 RVA: 0x0093BB0E File Offset: 0x00939D0E
		public ulong OwnerRowset { get; set; }

		// Token: 0x17007FFA RID: 32762
		// (get) Token: 0x06019B91 RID: 105361 RVA: 0x0093BB17 File Offset: 0x00939D17
		// (set) Token: 0x06019B92 RID: 105362 RVA: 0x0093BB1F File Offset: 0x00939D1F
		public ulong TrackingTableRowset { get; set; }

		// Token: 0x17007FFB RID: 32763
		// (get) Token: 0x06019B93 RID: 105363 RVA: 0x0093BB28 File Offset: 0x00939D28
		// (set) Token: 0x06019B94 RID: 105364 RVA: 0x0093BB30 File Offset: 0x00939D30
		public ulong SecondaryRowset { get; set; }

		// Token: 0x17007FFC RID: 32764
		// (get) Token: 0x06019B95 RID: 105365 RVA: 0x0093BB39 File Offset: 0x00939D39
		// (set) Token: 0x06019B96 RID: 105366 RVA: 0x0093BB41 File Offset: 0x00939D41
		public SqlserverOibLobCleanupResult CleanupResult { get; set; }

		// Token: 0x17007FFD RID: 32765
		// (get) Token: 0x06019B97 RID: 105367 RVA: 0x0093BB4A File Offset: 0x00939D4A
		public override string EventName
		{
			get
			{
				return "sqlserver.oiblob_cleanup_end";
			}
		}

		// Token: 0x06019B98 RID: 105368 RVA: 0x0093BB54 File Offset: 0x00939D54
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
			case 4:
				this.CleanupResult = (SqlserverOibLobCleanupResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
