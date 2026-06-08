using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA2 RID: 11170
	internal sealed class LocksLockTimeouts : SqlExtendedEvent
	{
		// Token: 0x17008925 RID: 35109
		// (get) Token: 0x0601AF80 RID: 110464 RVA: 0x00950EEB File Offset: 0x0094F0EB
		// (set) Token: 0x0601AF81 RID: 110465 RVA: 0x00950EF3 File Offset: 0x0094F0F3
		public ulong Count { get; set; }

		// Token: 0x17008926 RID: 35110
		// (get) Token: 0x0601AF82 RID: 110466 RVA: 0x00950EFC File Offset: 0x0094F0FC
		// (set) Token: 0x0601AF83 RID: 110467 RVA: 0x00950F04 File Offset: 0x0094F104
		public ulong LockType { get; set; }

		// Token: 0x17008927 RID: 35111
		// (get) Token: 0x0601AF84 RID: 110468 RVA: 0x00950F0D File Offset: 0x0094F10D
		public override string EventName
		{
			get
			{
				return "sqlserver.locks_lock_timeouts";
			}
		}

		// Token: 0x0601AF85 RID: 110469 RVA: 0x00950F14 File Offset: 0x0094F114
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LockType = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
