using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BA4 RID: 11172
	internal sealed class LocksLockWaits : SqlExtendedEvent
	{
		// Token: 0x1700892B RID: 35115
		// (get) Token: 0x0601AF8E RID: 110478 RVA: 0x00950FD1 File Offset: 0x0094F1D1
		// (set) Token: 0x0601AF8F RID: 110479 RVA: 0x00950FD9 File Offset: 0x0094F1D9
		public ulong Count { get; set; }

		// Token: 0x1700892C RID: 35116
		// (get) Token: 0x0601AF90 RID: 110480 RVA: 0x00950FE2 File Offset: 0x0094F1E2
		// (set) Token: 0x0601AF91 RID: 110481 RVA: 0x00950FEA File Offset: 0x0094F1EA
		public long Increment { get; set; }

		// Token: 0x1700892D RID: 35117
		// (get) Token: 0x0601AF92 RID: 110482 RVA: 0x00950FF3 File Offset: 0x0094F1F3
		// (set) Token: 0x0601AF93 RID: 110483 RVA: 0x00950FFB File Offset: 0x0094F1FB
		public ulong LockType { get; set; }

		// Token: 0x1700892E RID: 35118
		// (get) Token: 0x0601AF94 RID: 110484 RVA: 0x00951004 File Offset: 0x0094F204
		public override string EventName
		{
			get
			{
				return "sqlserver.locks_lock_waits";
			}
		}

		// Token: 0x0601AF95 RID: 110485 RVA: 0x0095100C File Offset: 0x0094F20C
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
