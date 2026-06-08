using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACB RID: 10955
	internal sealed class ContextSwitchCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x1700844A RID: 33866
		// (get) Token: 0x0601A4F3 RID: 107763 RVA: 0x00945989 File Offset: 0x00943B89
		// (set) Token: 0x0601A4F4 RID: 107764 RVA: 0x00945991 File Offset: 0x00943B91
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x1700844B RID: 33867
		// (get) Token: 0x0601A4F5 RID: 107765 RVA: 0x0094599A File Offset: 0x00943B9A
		// (set) Token: 0x0601A4F6 RID: 107766 RVA: 0x009459A2 File Offset: 0x00943BA2
		public long TaskAddress { get; set; }

		// Token: 0x1700844C RID: 33868
		// (get) Token: 0x0601A4F7 RID: 107767 RVA: 0x009459AB File Offset: 0x00943BAB
		// (set) Token: 0x0601A4F8 RID: 107768 RVA: 0x009459B3 File Offset: 0x00943BB3
		public SqlosTaskTransition Transition { get; set; }

		// Token: 0x1700844D RID: 33869
		// (get) Token: 0x0601A4F9 RID: 107769 RVA: 0x009459BC File Offset: 0x00943BBC
		public override string EventName
		{
			get
			{
				return "sqlos.context_switch_callback_executed";
			}
		}

		// Token: 0x0601A4FA RID: 107770 RVA: 0x009459C4 File Offset: 0x00943BC4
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
			case 2:
				this.Transition = (SqlosTaskTransition)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
