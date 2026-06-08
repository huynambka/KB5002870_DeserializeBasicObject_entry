using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002837 RID: 10295
	internal sealed class DeadlockSchedulerCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x170075B1 RID: 30129
		// (get) Token: 0x0601856C RID: 99692 RVA: 0x00923FC9 File Offset: 0x009221C9
		// (set) Token: 0x0601856D RID: 99693 RVA: 0x00923FD1 File Offset: 0x009221D1
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170075B2 RID: 30130
		// (get) Token: 0x0601856E RID: 99694 RVA: 0x00923FDA File Offset: 0x009221DA
		// (set) Token: 0x0601856F RID: 99695 RVA: 0x00923FE2 File Offset: 0x009221E2
		public ushort NodeId { get; set; }

		// Token: 0x170075B3 RID: 30131
		// (get) Token: 0x06018570 RID: 99696 RVA: 0x00923FEB File Offset: 0x009221EB
		// (set) Token: 0x06018571 RID: 99697 RVA: 0x00923FF3 File Offset: 0x009221F3
		public SqlosWaitTypes WaitedResource { get; set; }

		// Token: 0x170075B4 RID: 30132
		// (get) Token: 0x06018572 RID: 99698 RVA: 0x00923FFC File Offset: 0x009221FC
		public override string EventName
		{
			get
			{
				return "sqlos.deadlock_scheduler_callback_executed";
			}
		}

		// Token: 0x06018573 RID: 99699 RVA: 0x00924004 File Offset: 0x00922204
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WaitedResource = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
