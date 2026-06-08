using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE1 RID: 10977
	internal sealed class NonYieldingSchedulerCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x170084C2 RID: 33986
		// (get) Token: 0x0601A5F9 RID: 108025 RVA: 0x00946B4D File Offset: 0x00944D4D
		// (set) Token: 0x0601A5FA RID: 108026 RVA: 0x00946B55 File Offset: 0x00944D55
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170084C3 RID: 33987
		// (get) Token: 0x0601A5FB RID: 108027 RVA: 0x00946B5E File Offset: 0x00944D5E
		// (set) Token: 0x0601A5FC RID: 108028 RVA: 0x00946B66 File Offset: 0x00944D66
		public long TaskAddress { get; set; }

		// Token: 0x170084C4 RID: 33988
		// (get) Token: 0x0601A5FD RID: 108029 RVA: 0x00946B6F File Offset: 0x00944D6F
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_scheduler_callback_executed";
			}
		}

		// Token: 0x0601A5FE RID: 108030 RVA: 0x00946B78 File Offset: 0x00944D78
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
