using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B02 RID: 11010
	internal sealed class BrokerTaskIdempotentInvokeBegin : SqlExtendedEvent
	{
		// Token: 0x170085C8 RID: 34248
		// (get) Token: 0x0601A826 RID: 108582 RVA: 0x009491C8 File Offset: 0x009473C8
		// (set) Token: 0x0601A827 RID: 108583 RVA: 0x009491D0 File Offset: 0x009473D0
		public long HandlerAddress { get; set; }

		// Token: 0x170085C9 RID: 34249
		// (get) Token: 0x0601A828 RID: 108584 RVA: 0x009491D9 File Offset: 0x009473D9
		// (set) Token: 0x0601A829 RID: 108585 RVA: 0x009491E1 File Offset: 0x009473E1
		public SqlserverBrokerTaskIdempotentType TaskType { get; set; }

		// Token: 0x170085CA RID: 34250
		// (get) Token: 0x0601A82A RID: 108586 RVA: 0x009491EA File Offset: 0x009473EA
		// (set) Token: 0x0601A82B RID: 108587 RVA: 0x009491F2 File Offset: 0x009473F2
		public long TaskAddress { get; set; }

		// Token: 0x170085CB RID: 34251
		// (get) Token: 0x0601A82C RID: 108588 RVA: 0x009491FB File Offset: 0x009473FB
		// (set) Token: 0x0601A82D RID: 108589 RVA: 0x00949203 File Offset: 0x00947403
		public int ScheduledTasks { get; set; }

		// Token: 0x170085CC RID: 34252
		// (get) Token: 0x0601A82E RID: 108590 RVA: 0x0094920C File Offset: 0x0094740C
		// (set) Token: 0x0601A82F RID: 108591 RVA: 0x00949214 File Offset: 0x00947414
		public string TaskDescription { get; set; }

		// Token: 0x170085CD RID: 34253
		// (get) Token: 0x0601A830 RID: 108592 RVA: 0x0094921D File Offset: 0x0094741D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_task_idempotent_invoke_begin";
			}
		}

		// Token: 0x0601A831 RID: 108593 RVA: 0x00949224 File Offset: 0x00947424
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.HandlerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TaskType = (SqlserverBrokerTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ScheduledTasks = Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
