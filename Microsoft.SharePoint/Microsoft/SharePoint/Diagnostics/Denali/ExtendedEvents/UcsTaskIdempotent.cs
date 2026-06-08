using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7B RID: 10875
	internal sealed class UcsTaskIdempotent : SqlDenaliExtendedEvent
	{
		// Token: 0x170083D4 RID: 33748
		// (get) Token: 0x0601A3F6 RID: 107510 RVA: 0x0094490C File Offset: 0x00942B0C
		// (set) Token: 0x0601A3F7 RID: 107511 RVA: 0x00944914 File Offset: 0x00942B14
		public string TaskAddress { get; set; }

		// Token: 0x170083D5 RID: 33749
		// (get) Token: 0x0601A3F8 RID: 107512 RVA: 0x0094491D File Offset: 0x00942B1D
		// (set) Token: 0x0601A3F9 RID: 107513 RVA: 0x00944925 File Offset: 0x00942B25
		public UcsTaskIdempotentType TaskType { get; set; }

		// Token: 0x170083D6 RID: 33750
		// (get) Token: 0x0601A3FA RID: 107514 RVA: 0x0094492E File Offset: 0x00942B2E
		// (set) Token: 0x0601A3FB RID: 107515 RVA: 0x00944936 File Offset: 0x00942B36
		public UcsTaskIdempotentEvent TaskEvent { get; set; }

		// Token: 0x170083D7 RID: 33751
		// (get) Token: 0x0601A3FC RID: 107516 RVA: 0x0094493F File Offset: 0x00942B3F
		// (set) Token: 0x0601A3FD RID: 107517 RVA: 0x00944947 File Offset: 0x00942B47
		public UcsTaskIdempotentState TaskStateOld { get; set; }

		// Token: 0x170083D8 RID: 33752
		// (get) Token: 0x0601A3FE RID: 107518 RVA: 0x00944950 File Offset: 0x00942B50
		// (set) Token: 0x0601A3FF RID: 107519 RVA: 0x00944958 File Offset: 0x00942B58
		public string TaskDescription { get; set; }

		// Token: 0x170083D9 RID: 33753
		// (get) Token: 0x0601A400 RID: 107520 RVA: 0x00944961 File Offset: 0x00942B61
		public override string EventName
		{
			get
			{
				return "ucs.ucs_task_idempotent";
			}
		}

		// Token: 0x0601A401 RID: 107521 RVA: 0x00944968 File Offset: 0x00942B68
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.TaskType = (UcsTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TaskEvent = (UcsTaskIdempotentEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TaskStateOld = (UcsTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TaskDescription = value;
				return;
			default:
				return;
			}
		}
	}
}
