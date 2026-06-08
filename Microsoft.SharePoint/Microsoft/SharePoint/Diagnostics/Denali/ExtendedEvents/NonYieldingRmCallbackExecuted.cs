using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200284E RID: 10318
	internal sealed class NonYieldingRmCallbackExecuted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007665 RID: 30309
		// (get) Token: 0x060186EB RID: 100075 RVA: 0x009259F3 File Offset: 0x00923BF3
		// (set) Token: 0x060186EC RID: 100076 RVA: 0x009259FB File Offset: 0x00923BFB
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x17007666 RID: 30310
		// (get) Token: 0x060186ED RID: 100077 RVA: 0x00925A04 File Offset: 0x00923C04
		// (set) Token: 0x060186EE RID: 100078 RVA: 0x00925A0C File Offset: 0x00923C0C
		public string TaskAddress { get; set; }

		// Token: 0x17007667 RID: 30311
		// (get) Token: 0x060186EF RID: 100079 RVA: 0x00925A15 File Offset: 0x00923C15
		public override string EventName
		{
			get
			{
				return "sqlos.non_yielding_rm_callback_executed";
			}
		}

		// Token: 0x060186F0 RID: 100080 RVA: 0x00925A1C File Offset: 0x00923C1C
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
