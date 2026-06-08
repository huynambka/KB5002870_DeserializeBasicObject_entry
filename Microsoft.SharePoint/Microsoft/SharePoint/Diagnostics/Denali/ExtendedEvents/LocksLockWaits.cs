using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002997 RID: 10647
	internal sealed class LocksLockWaits : SqlDenaliExtendedEvent
	{
		// Token: 0x17007ECC RID: 32460
		// (get) Token: 0x06019902 RID: 104706 RVA: 0x00938F47 File Offset: 0x00937147
		// (set) Token: 0x06019903 RID: 104707 RVA: 0x00938F4F File Offset: 0x0093714F
		public ulong Count { get; set; }

		// Token: 0x17007ECD RID: 32461
		// (get) Token: 0x06019904 RID: 104708 RVA: 0x00938F58 File Offset: 0x00937158
		// (set) Token: 0x06019905 RID: 104709 RVA: 0x00938F60 File Offset: 0x00937160
		public long Increment { get; set; }

		// Token: 0x17007ECE RID: 32462
		// (get) Token: 0x06019906 RID: 104710 RVA: 0x00938F69 File Offset: 0x00937169
		// (set) Token: 0x06019907 RID: 104711 RVA: 0x00938F71 File Offset: 0x00937171
		public ulong LockType { get; set; }

		// Token: 0x17007ECF RID: 32463
		// (get) Token: 0x06019908 RID: 104712 RVA: 0x00938F7A File Offset: 0x0093717A
		public override string EventName
		{
			get
			{
				return "sqlserver.locks_lock_waits";
			}
		}

		// Token: 0x06019909 RID: 104713 RVA: 0x00938F84 File Offset: 0x00937184
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LockType = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
