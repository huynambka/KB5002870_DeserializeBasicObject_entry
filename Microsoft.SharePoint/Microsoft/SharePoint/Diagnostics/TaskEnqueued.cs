using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF3 RID: 10995
	internal sealed class TaskEnqueued : SqlExtendedEvent
	{
		// Token: 0x17008568 RID: 34152
		// (get) Token: 0x0601A757 RID: 108375 RVA: 0x00948437 File Offset: 0x00946637
		// (set) Token: 0x0601A758 RID: 108376 RVA: 0x0094843F File Offset: 0x0094663F
		public long TaskAddress { get; set; }

		// Token: 0x17008569 RID: 34153
		// (get) Token: 0x0601A759 RID: 108377 RVA: 0x00948448 File Offset: 0x00946648
		// (set) Token: 0x0601A75A RID: 108378 RVA: 0x00948450 File Offset: 0x00946650
		public long WorkerAddress { get; set; }

		// Token: 0x1700856A RID: 34154
		// (get) Token: 0x0601A75B RID: 108379 RVA: 0x00948459 File Offset: 0x00946659
		// (set) Token: 0x0601A75C RID: 108380 RVA: 0x00948461 File Offset: 0x00946661
		public uint SchedulerId { get; set; }

		// Token: 0x1700856B RID: 34155
		// (get) Token: 0x0601A75D RID: 108381 RVA: 0x0094846A File Offset: 0x0094666A
		public override string EventName
		{
			get
			{
				return "sqlos.task_enqueued";
			}
		}

		// Token: 0x0601A75E RID: 108382 RVA: 0x00948474 File Offset: 0x00946674
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WorkerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
