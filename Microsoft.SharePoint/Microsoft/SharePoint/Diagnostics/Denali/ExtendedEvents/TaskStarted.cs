using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002868 RID: 10344
	internal sealed class TaskStarted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007738 RID: 30520
		// (get) Token: 0x060188AB RID: 100523 RVA: 0x0092787F File Offset: 0x00925A7F
		// (set) Token: 0x060188AC RID: 100524 RVA: 0x00927887 File Offset: 0x00925A87
		public string TaskAddress { get; set; }

		// Token: 0x17007739 RID: 30521
		// (get) Token: 0x060188AD RID: 100525 RVA: 0x00927890 File Offset: 0x00925A90
		// (set) Token: 0x060188AE RID: 100526 RVA: 0x00927898 File Offset: 0x00925A98
		public string EntryPoint { get; set; }

		// Token: 0x1700773A RID: 30522
		// (get) Token: 0x060188AF RID: 100527 RVA: 0x009278A1 File Offset: 0x00925AA1
		// (set) Token: 0x060188B0 RID: 100528 RVA: 0x009278A9 File Offset: 0x00925AA9
		public ulong PendingTime { get; set; }

		// Token: 0x1700773B RID: 30523
		// (get) Token: 0x060188B1 RID: 100529 RVA: 0x009278B2 File Offset: 0x00925AB2
		public override string EventName
		{
			get
			{
				return "sqlos.task_started";
			}
		}

		// Token: 0x060188B2 RID: 100530 RVA: 0x009278BC File Offset: 0x00925ABC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.EntryPoint = value;
				return;
			case 2:
				this.PendingTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
