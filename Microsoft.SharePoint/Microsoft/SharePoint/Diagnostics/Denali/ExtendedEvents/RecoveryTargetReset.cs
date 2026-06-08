using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A31 RID: 10801
	internal sealed class RecoveryTargetReset : SqlDenaliExtendedEvent
	{
		// Token: 0x1700822D RID: 33325
		// (get) Token: 0x0601A05E RID: 106590 RVA: 0x00940C6D File Offset: 0x0093EE6D
		// (set) Token: 0x0601A05F RID: 106591 RVA: 0x00940C75 File Offset: 0x0093EE75
		public uint DatabaseId { get; set; }

		// Token: 0x1700822E RID: 33326
		// (get) Token: 0x0601A060 RID: 106592 RVA: 0x00940C7E File Offset: 0x0093EE7E
		// (set) Token: 0x0601A061 RID: 106593 RVA: 0x00940C86 File Offset: 0x0093EE86
		public ulong NewTargetTime { get; set; }

		// Token: 0x1700822F RID: 33327
		// (get) Token: 0x0601A062 RID: 106594 RVA: 0x00940C8F File Offset: 0x0093EE8F
		// (set) Token: 0x0601A063 RID: 106595 RVA: 0x00940C97 File Offset: 0x0093EE97
		public ulong DirtyPageReadTime { get; set; }

		// Token: 0x17008230 RID: 33328
		// (get) Token: 0x0601A064 RID: 106596 RVA: 0x00940CA0 File Offset: 0x0093EEA0
		// (set) Token: 0x0601A065 RID: 106597 RVA: 0x00940CA8 File Offset: 0x0093EEA8
		public ulong DirtyPageCount { get; set; }

		// Token: 0x17008231 RID: 33329
		// (get) Token: 0x0601A066 RID: 106598 RVA: 0x00940CB1 File Offset: 0x0093EEB1
		public override string EventName
		{
			get
			{
				return "sqlserver.recovery_target_reset";
			}
		}

		// Token: 0x0601A067 RID: 106599 RVA: 0x00940CB8 File Offset: 0x0093EEB8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NewTargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
