using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002866 RID: 10342
	internal sealed class TaskCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007730 RID: 30512
		// (get) Token: 0x06018899 RID: 100505 RVA: 0x00927767 File Offset: 0x00925967
		// (set) Token: 0x0601889A RID: 100506 RVA: 0x0092776F File Offset: 0x0092596F
		public string TaskAddress { get; set; }

		// Token: 0x17007731 RID: 30513
		// (get) Token: 0x0601889B RID: 100507 RVA: 0x00927778 File Offset: 0x00925978
		// (set) Token: 0x0601889C RID: 100508 RVA: 0x00927780 File Offset: 0x00925980
		public ulong CpuTime { get; set; }

		// Token: 0x17007732 RID: 30514
		// (get) Token: 0x0601889D RID: 100509 RVA: 0x00927789 File Offset: 0x00925989
		// (set) Token: 0x0601889E RID: 100510 RVA: 0x00927791 File Offset: 0x00925991
		public ulong Duration { get; set; }

		// Token: 0x17007733 RID: 30515
		// (get) Token: 0x0601889F RID: 100511 RVA: 0x0092779A File Offset: 0x0092599A
		public override string EventName
		{
			get
			{
				return "sqlos.task_completed";
			}
		}

		// Token: 0x060188A0 RID: 100512 RVA: 0x009277A4 File Offset: 0x009259A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
