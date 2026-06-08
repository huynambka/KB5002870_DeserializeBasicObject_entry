using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7C RID: 10876
	internal sealed class UcsTaskPeriodicWork : SqlDenaliExtendedEvent
	{
		// Token: 0x170083DA RID: 33754
		// (get) Token: 0x0601A403 RID: 107523 RVA: 0x009449DF File Offset: 0x00942BDF
		// (set) Token: 0x0601A404 RID: 107524 RVA: 0x009449E7 File Offset: 0x00942BE7
		public UcsOperationStage Stage { get; set; }

		// Token: 0x170083DB RID: 33755
		// (get) Token: 0x0601A405 RID: 107525 RVA: 0x009449F0 File Offset: 0x00942BF0
		// (set) Token: 0x0601A406 RID: 107526 RVA: 0x009449F8 File Offset: 0x00942BF8
		public uint NumHandlersStarted { get; set; }

		// Token: 0x170083DC RID: 33756
		// (get) Token: 0x0601A407 RID: 107527 RVA: 0x00944A01 File Offset: 0x00942C01
		public override string EventName
		{
			get
			{
				return "ucs.ucs_task_periodic_work";
			}
		}

		// Token: 0x0601A408 RID: 107528 RVA: 0x00944A08 File Offset: 0x00942C08
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NumHandlersStarted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
