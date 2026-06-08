using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002867 RID: 10343
	internal sealed class TaskEnqueued : SqlDenaliExtendedEvent
	{
		// Token: 0x17007734 RID: 30516
		// (get) Token: 0x060188A2 RID: 100514 RVA: 0x009277F9 File Offset: 0x009259F9
		// (set) Token: 0x060188A3 RID: 100515 RVA: 0x00927801 File Offset: 0x00925A01
		public string TaskAddress { get; set; }

		// Token: 0x17007735 RID: 30517
		// (get) Token: 0x060188A4 RID: 100516 RVA: 0x0092780A File Offset: 0x00925A0A
		// (set) Token: 0x060188A5 RID: 100517 RVA: 0x00927812 File Offset: 0x00925A12
		public string WorkerAddress { get; set; }

		// Token: 0x17007736 RID: 30518
		// (get) Token: 0x060188A6 RID: 100518 RVA: 0x0092781B File Offset: 0x00925A1B
		// (set) Token: 0x060188A7 RID: 100519 RVA: 0x00927823 File Offset: 0x00925A23
		public uint SchedulerId { get; set; }

		// Token: 0x17007737 RID: 30519
		// (get) Token: 0x060188A8 RID: 100520 RVA: 0x0092782C File Offset: 0x00925A2C
		public override string EventName
		{
			get
			{
				return "sqlos.task_enqueued";
			}
		}

		// Token: 0x060188A9 RID: 100521 RVA: 0x00927834 File Offset: 0x00925A34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.WorkerAddress = value;
				return;
			case 2:
				this.SchedulerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
