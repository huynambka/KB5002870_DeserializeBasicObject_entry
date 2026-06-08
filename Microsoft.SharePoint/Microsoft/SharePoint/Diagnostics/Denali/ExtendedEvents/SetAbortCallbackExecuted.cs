using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002862 RID: 10338
	internal sealed class SetAbortCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700771F RID: 30495
		// (get) Token: 0x06018873 RID: 100467 RVA: 0x00927511 File Offset: 0x00925711
		// (set) Token: 0x06018874 RID: 100468 RVA: 0x00927519 File Offset: 0x00925719
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007720 RID: 30496
		// (get) Token: 0x06018875 RID: 100469 RVA: 0x00927522 File Offset: 0x00925722
		// (set) Token: 0x06018876 RID: 100470 RVA: 0x0092752A File Offset: 0x0092572A
		public string TaskAddress { get; set; }

		// Token: 0x17007721 RID: 30497
		// (get) Token: 0x06018877 RID: 100471 RVA: 0x00927533 File Offset: 0x00925733
		public override string EventName
		{
			get
			{
				return "sqlos.set_abort_callback_executed";
			}
		}

		// Token: 0x06018878 RID: 100472 RVA: 0x0092753C File Offset: 0x0092573C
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
