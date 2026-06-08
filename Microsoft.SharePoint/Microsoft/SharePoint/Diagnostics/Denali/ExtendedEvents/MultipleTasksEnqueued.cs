using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284A RID: 10314
	internal sealed class MultipleTasksEnqueued : SqlDenaliExtendedEvent
	{
		// Token: 0x17007656 RID: 30294
		// (get) Token: 0x060186C9 RID: 100041 RVA: 0x009257B9 File Offset: 0x009239B9
		// (set) Token: 0x060186CA RID: 100042 RVA: 0x009257C1 File Offset: 0x009239C1
		public uint TasksCount { get; set; }

		// Token: 0x17007657 RID: 30295
		// (get) Token: 0x060186CB RID: 100043 RVA: 0x009257CA File Offset: 0x009239CA
		// (set) Token: 0x060186CC RID: 100044 RVA: 0x009257D2 File Offset: 0x009239D2
		public uint ExecutionFlags { get; set; }

		// Token: 0x17007658 RID: 30296
		// (get) Token: 0x060186CD RID: 100045 RVA: 0x009257DB File Offset: 0x009239DB
		public override string EventName
		{
			get
			{
				return "sqlos.multiple_tasks_enqueued";
			}
		}

		// Token: 0x060186CE RID: 100046 RVA: 0x009257E4 File Offset: 0x009239E4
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
