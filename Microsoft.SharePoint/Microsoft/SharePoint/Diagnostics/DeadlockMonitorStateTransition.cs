using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B83 RID: 11139
	internal sealed class DeadlockMonitorStateTransition : SqlExtendedEvent
	{
		// Token: 0x1700883A RID: 34874
		// (get) Token: 0x0601AD8B RID: 109963 RVA: 0x0094ED1E File Offset: 0x0094CF1E
		// (set) Token: 0x0601AD8C RID: 109964 RVA: 0x0094ED26 File Offset: 0x0094CF26
		public ulong CountCycles { get; set; }

		// Token: 0x1700883B RID: 34875
		// (get) Token: 0x0601AD8D RID: 109965 RVA: 0x0094ED2F File Offset: 0x0094CF2F
		// (set) Token: 0x0601AD8E RID: 109966 RVA: 0x0094ED37 File Offset: 0x0094CF37
		public ushort PrevState { get; set; }

		// Token: 0x1700883C RID: 34876
		// (get) Token: 0x0601AD8F RID: 109967 RVA: 0x0094ED40 File Offset: 0x0094CF40
		// (set) Token: 0x0601AD90 RID: 109968 RVA: 0x0094ED48 File Offset: 0x0094CF48
		public ushort NewState { get; set; }

		// Token: 0x1700883D RID: 34877
		// (get) Token: 0x0601AD91 RID: 109969 RVA: 0x0094ED51 File Offset: 0x0094CF51
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_state_transition";
			}
		}

		// Token: 0x0601AD92 RID: 109970 RVA: 0x0094ED58 File Offset: 0x0094CF58
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PrevState = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NewState = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
