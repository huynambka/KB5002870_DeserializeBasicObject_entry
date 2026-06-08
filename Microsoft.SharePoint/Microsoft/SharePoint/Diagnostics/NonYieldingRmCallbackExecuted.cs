using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE0 RID: 10976
	internal sealed class NonYieldingRmCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x170084BF RID: 33983
		// (get) Token: 0x0601A5F2 RID: 108018 RVA: 0x00946AD9 File Offset: 0x00944CD9
		// (set) Token: 0x0601A5F3 RID: 108019 RVA: 0x00946AE1 File Offset: 0x00944CE1
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x170084C0 RID: 33984
		// (get) Token: 0x0601A5F4 RID: 108020 RVA: 0x00946AEA File Offset: 0x00944CEA
		// (set) Token: 0x0601A5F5 RID: 108021 RVA: 0x00946AF2 File Offset: 0x00944CF2
		public long TaskAddress { get; set; }

		// Token: 0x170084C1 RID: 33985
		// (get) Token: 0x0601A5F6 RID: 108022 RVA: 0x00946AFB File Offset: 0x00944CFB
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_rm_callback_executed";
			}
		}

		// Token: 0x0601A5F7 RID: 108023 RVA: 0x00946B04 File Offset: 0x00944D04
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
