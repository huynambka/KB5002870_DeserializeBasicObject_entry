using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA3 RID: 11171
	internal sealed class LocksLockTimeoutsGreaterThan0 : SqlExtendedEvent
	{
		// Token: 0x17008928 RID: 35112
		// (get) Token: 0x0601AF87 RID: 110471 RVA: 0x00950F5D File Offset: 0x0094F15D
		// (set) Token: 0x0601AF88 RID: 110472 RVA: 0x00950F65 File Offset: 0x0094F165
		public ulong Count { get; set; }

		// Token: 0x17008929 RID: 35113
		// (get) Token: 0x0601AF89 RID: 110473 RVA: 0x00950F6E File Offset: 0x0094F16E
		// (set) Token: 0x0601AF8A RID: 110474 RVA: 0x00950F76 File Offset: 0x0094F176
		public ulong LockType { get; set; }

		// Token: 0x1700892A RID: 35114
		// (get) Token: 0x0601AF8B RID: 110475 RVA: 0x00950F7F File Offset: 0x0094F17F
		public override string EventName
		{
			get
			{
				return "sqlserver.locks_lock_timeouts_greater_than_0";
			}
		}

		// Token: 0x0601AF8C RID: 110476 RVA: 0x00950F88 File Offset: 0x0094F188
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
