using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FA RID: 10490
	internal sealed class DeadlockMonitorStateTransition : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A60 RID: 31328
		// (get) Token: 0x06018F8D RID: 102285 RVA: 0x0092ED1E File Offset: 0x0092CF1E
		// (set) Token: 0x06018F8E RID: 102286 RVA: 0x0092ED26 File Offset: 0x0092CF26
		public ulong CountCycles { get; set; }

		// Token: 0x17007A61 RID: 31329
		// (get) Token: 0x06018F8F RID: 102287 RVA: 0x0092ED2F File Offset: 0x0092CF2F
		// (set) Token: 0x06018F90 RID: 102288 RVA: 0x0092ED37 File Offset: 0x0092CF37
		public ushort PrevState { get; set; }

		// Token: 0x17007A62 RID: 31330
		// (get) Token: 0x06018F91 RID: 102289 RVA: 0x0092ED40 File Offset: 0x0092CF40
		// (set) Token: 0x06018F92 RID: 102290 RVA: 0x0092ED48 File Offset: 0x0092CF48
		public ushort NewState { get; set; }

		// Token: 0x17007A63 RID: 31331
		// (get) Token: 0x06018F93 RID: 102291 RVA: 0x0092ED51 File Offset: 0x0092CF51
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_state_transition";
			}
		}

		// Token: 0x06018F94 RID: 102292 RVA: 0x0092ED58 File Offset: 0x0092CF58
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
