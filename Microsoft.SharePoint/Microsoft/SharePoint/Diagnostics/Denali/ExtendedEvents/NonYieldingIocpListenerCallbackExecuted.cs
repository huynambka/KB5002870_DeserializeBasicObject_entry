using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284D RID: 10317
	internal sealed class NonYieldingIocpListenerCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007662 RID: 30306
		// (get) Token: 0x060186E4 RID: 100068 RVA: 0x00925989 File Offset: 0x00923B89
		// (set) Token: 0x060186E5 RID: 100069 RVA: 0x00925991 File Offset: 0x00923B91
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007663 RID: 30307
		// (get) Token: 0x060186E6 RID: 100070 RVA: 0x0092599A File Offset: 0x00923B9A
		// (set) Token: 0x060186E7 RID: 100071 RVA: 0x009259A2 File Offset: 0x00923BA2
		public string TaskAddress { get; set; }

		// Token: 0x17007664 RID: 30308
		// (get) Token: 0x060186E8 RID: 100072 RVA: 0x009259AB File Offset: 0x00923BAB
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_iocp_listener_callback_executed";
			}
		}

		// Token: 0x060186E9 RID: 100073 RVA: 0x009259B4 File Offset: 0x00923BB4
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
