using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284F RID: 10319
	internal sealed class NonYieldingSchedulerCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007668 RID: 30312
		// (get) Token: 0x060186F2 RID: 100082 RVA: 0x00925A5B File Offset: 0x00923C5B
		// (set) Token: 0x060186F3 RID: 100083 RVA: 0x00925A63 File Offset: 0x00923C63
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007669 RID: 30313
		// (get) Token: 0x060186F4 RID: 100084 RVA: 0x00925A6C File Offset: 0x00923C6C
		// (set) Token: 0x060186F5 RID: 100085 RVA: 0x00925A74 File Offset: 0x00923C74
		public string TaskAddress { get; set; }

		// Token: 0x1700766A RID: 30314
		// (get) Token: 0x060186F6 RID: 100086 RVA: 0x00925A7D File Offset: 0x00923C7D
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_scheduler_callback_executed";
			}
		}

		// Token: 0x060186F7 RID: 100087 RVA: 0x00925A84 File Offset: 0x00923C84
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TaskAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
