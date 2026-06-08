using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF1 RID: 10993
	internal sealed class SetAbortCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x1700855F RID: 34143
		// (get) Token: 0x0601A743 RID: 108355 RVA: 0x009482D9 File Offset: 0x009464D9
		// (set) Token: 0x0601A744 RID: 108356 RVA: 0x009482E1 File Offset: 0x009464E1
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008560 RID: 34144
		// (get) Token: 0x0601A745 RID: 108357 RVA: 0x009482EA File Offset: 0x009464EA
		// (set) Token: 0x0601A746 RID: 108358 RVA: 0x009482F2 File Offset: 0x009464F2
		public long TaskAddress { get; set; }

		// Token: 0x17008561 RID: 34145
		// (get) Token: 0x0601A747 RID: 108359 RVA: 0x009482FB File Offset: 0x009464FB
		public override string EventName
		{
			get
			{
				return "sqlos.set_abort_callback_executed";
			}
		}

		// Token: 0x0601A748 RID: 108360 RVA: 0x00948304 File Offset: 0x00946504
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
