using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADF RID: 10975
	internal sealed class NonYieldingIocpListenerCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x170084BC RID: 33980
		// (get) Token: 0x0601A5EB RID: 108011 RVA: 0x00946A65 File Offset: 0x00944C65
		// (set) Token: 0x0601A5EC RID: 108012 RVA: 0x00946A6D File Offset: 0x00944C6D
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170084BD RID: 33981
		// (get) Token: 0x0601A5ED RID: 108013 RVA: 0x00946A76 File Offset: 0x00944C76
		// (set) Token: 0x0601A5EE RID: 108014 RVA: 0x00946A7E File Offset: 0x00944C7E
		public long TaskAddress { get; set; }

		// Token: 0x170084BE RID: 33982
		// (get) Token: 0x0601A5EF RID: 108015 RVA: 0x00946A87 File Offset: 0x00944C87
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_iocp_listener_callback_executed";
			}
		}

		// Token: 0x0601A5F0 RID: 108016 RVA: 0x00946A90 File Offset: 0x00944C90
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
