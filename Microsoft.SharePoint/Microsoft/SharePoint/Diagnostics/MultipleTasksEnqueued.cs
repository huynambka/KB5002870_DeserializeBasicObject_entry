using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADC RID: 10972
	internal sealed class MultipleTasksEnqueued : SqlExtendedEvent
	{
		// Token: 0x170084B0 RID: 33968
		// (get) Token: 0x0601A5D0 RID: 107984 RVA: 0x00946895 File Offset: 0x00944A95
		// (set) Token: 0x0601A5D1 RID: 107985 RVA: 0x0094689D File Offset: 0x00944A9D
		public uint TasksCount { get; set; }

		// Token: 0x170084B1 RID: 33969
		// (get) Token: 0x0601A5D2 RID: 107986 RVA: 0x009468A6 File Offset: 0x00944AA6
		// (set) Token: 0x0601A5D3 RID: 107987 RVA: 0x009468AE File Offset: 0x00944AAE
		public uint ExecutionFlags { get; set; }

		// Token: 0x170084B2 RID: 33970
		// (get) Token: 0x0601A5D4 RID: 107988 RVA: 0x009468B7 File Offset: 0x00944AB7
		public override string EventName
		{
			get
			{
				return "sqlos.multiple_tasks_enqueued";
			}
		}

		// Token: 0x0601A5D5 RID: 107989 RVA: 0x009468C0 File Offset: 0x00944AC0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TasksCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ExecutionFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
