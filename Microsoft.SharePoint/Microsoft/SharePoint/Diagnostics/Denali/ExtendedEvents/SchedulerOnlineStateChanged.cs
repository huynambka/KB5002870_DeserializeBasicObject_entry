using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200285F RID: 10335
	internal sealed class SchedulerOnlineStateChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x1700770E RID: 30478
		// (get) Token: 0x0601884E RID: 100430 RVA: 0x009272B0 File Offset: 0x009254B0
		// (set) Token: 0x0601884F RID: 100431 RVA: 0x009272B8 File Offset: 0x009254B8
		public uint Id { get; set; }

		// Token: 0x1700770F RID: 30479
		// (get) Token: 0x06018850 RID: 100432 RVA: 0x009272C1 File Offset: 0x009254C1
		// (set) Token: 0x06018851 RID: 100433 RVA: 0x009272C9 File Offset: 0x009254C9
		public bool IsOnline { get; set; }

		// Token: 0x17007710 RID: 30480
		// (get) Token: 0x06018852 RID: 100434 RVA: 0x009272D2 File Offset: 0x009254D2
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_online_state_changed";
			}
		}

		// Token: 0x06018853 RID: 100435 RVA: 0x009272DC File Offset: 0x009254DC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsOnline = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
