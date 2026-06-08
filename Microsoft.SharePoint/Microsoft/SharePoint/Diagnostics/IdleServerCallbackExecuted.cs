using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AD5 RID: 10965
	internal sealed class IdleServerCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x1700846F RID: 33903
		// (get) Token: 0x0601A547 RID: 107847 RVA: 0x00945EE9 File Offset: 0x009440E9
		// (set) Token: 0x0601A548 RID: 107848 RVA: 0x00945EF1 File Offset: 0x009440F1
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17008470 RID: 33904
		// (get) Token: 0x0601A549 RID: 107849 RVA: 0x00945EFA File Offset: 0x009440FA
		// (set) Token: 0x0601A54A RID: 107850 RVA: 0x00945F02 File Offset: 0x00944102
		public SqlosWakeUpReason WakeUpReason { get; set; }

		// Token: 0x17008471 RID: 33905
		// (get) Token: 0x0601A54B RID: 107851 RVA: 0x00945F0B File Offset: 0x0094410B
		// (set) Token: 0x0601A54C RID: 107852 RVA: 0x00945F13 File Offset: 0x00944113
		public uint Interval { get; set; }

		// Token: 0x17008472 RID: 33906
		// (get) Token: 0x0601A54D RID: 107853 RVA: 0x00945F1C File Offset: 0x0094411C
		public override string EventName
		{
			get
			{
				return "sqlos.idle_server_callback_executed";
			}
		}

		// Token: 0x0601A54E RID: 107854 RVA: 0x00945F24 File Offset: 0x00944124
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WakeUpReason = (SqlosWakeUpReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Interval = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
