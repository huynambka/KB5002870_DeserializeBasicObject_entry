using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A30 RID: 10800
	internal sealed class RecoveryTargetMiss : SqlDenaliExtendedEvent
	{
		// Token: 0x17008228 RID: 33320
		// (get) Token: 0x0601A053 RID: 106579 RVA: 0x00940BAB File Offset: 0x0093EDAB
		// (set) Token: 0x0601A054 RID: 106580 RVA: 0x00940BB3 File Offset: 0x0093EDB3
		public uint DatabaseId { get; set; }

		// Token: 0x17008229 RID: 33321
		// (get) Token: 0x0601A055 RID: 106581 RVA: 0x00940BBC File Offset: 0x0093EDBC
		// (set) Token: 0x0601A056 RID: 106582 RVA: 0x00940BC4 File Offset: 0x0093EDC4
		public ulong TargetTime { get; set; }

		// Token: 0x1700822A RID: 33322
		// (get) Token: 0x0601A057 RID: 106583 RVA: 0x00940BCD File Offset: 0x0093EDCD
		// (set) Token: 0x0601A058 RID: 106584 RVA: 0x00940BD5 File Offset: 0x0093EDD5
		public ulong DirtyPageReadTime { get; set; }

		// Token: 0x1700822B RID: 33323
		// (get) Token: 0x0601A059 RID: 106585 RVA: 0x00940BDE File Offset: 0x0093EDDE
		// (set) Token: 0x0601A05A RID: 106586 RVA: 0x00940BE6 File Offset: 0x0093EDE6
		public ulong DirtyPageCount { get; set; }

		// Token: 0x1700822C RID: 33324
		// (get) Token: 0x0601A05B RID: 106587 RVA: 0x00940BEF File Offset: 0x0093EDEF
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_target_miss";
			}
		}

		// Token: 0x0601A05C RID: 106588 RVA: 0x00940BF8 File Offset: 0x0093EDF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DirtyPageReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DirtyPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
