using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ACF RID: 10959
	internal sealed class DeadlockSchedulerCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x17008456 RID: 33878
		// (get) Token: 0x0601A50F RID: 107791 RVA: 0x00945B4D File Offset: 0x00943D4D
		// (set) Token: 0x0601A510 RID: 107792 RVA: 0x00945B55 File Offset: 0x00943D55
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008457 RID: 33879
		// (get) Token: 0x0601A511 RID: 107793 RVA: 0x00945B5E File Offset: 0x00943D5E
		// (set) Token: 0x0601A512 RID: 107794 RVA: 0x00945B66 File Offset: 0x00943D66
		public ushort NodeId { get; set; }

		// Token: 0x17008458 RID: 33880
		// (get) Token: 0x0601A513 RID: 107795 RVA: 0x00945B6F File Offset: 0x00943D6F
		// (set) Token: 0x0601A514 RID: 107796 RVA: 0x00945B77 File Offset: 0x00943D77
		public SqlosWaitTypes WaitedResource { get; set; }

		// Token: 0x17008459 RID: 33881
		// (get) Token: 0x0601A515 RID: 107797 RVA: 0x00945B80 File Offset: 0x00943D80
		public override string EventName
		{
			get
			{
				return "sqlos.deadlock_scheduler_callback_executed";
			}
		}

		// Token: 0x0601A516 RID: 107798 RVA: 0x00945B88 File Offset: 0x00943D88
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
