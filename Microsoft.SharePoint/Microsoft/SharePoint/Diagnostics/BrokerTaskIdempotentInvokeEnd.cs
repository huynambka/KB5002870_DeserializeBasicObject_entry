using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B03 RID: 11011
	internal sealed class BrokerTaskIdempotentInvokeEnd : SqlExtendedEvent
	{
		// Token: 0x170085CE RID: 34254
		// (get) Token: 0x0601A833 RID: 108595 RVA: 0x009492A5 File Offset: 0x009474A5
		// (set) Token: 0x0601A834 RID: 108596 RVA: 0x009492AD File Offset: 0x009474AD
		public long HandlerAddress { get; set; }

		// Token: 0x170085CF RID: 34255
		// (get) Token: 0x0601A835 RID: 108597 RVA: 0x009492B6 File Offset: 0x009474B6
		// (set) Token: 0x0601A836 RID: 108598 RVA: 0x009492BE File Offset: 0x009474BE
		public SqlserverBrokerTaskIdempotentType TaskType { get; set; }

		// Token: 0x170085D0 RID: 34256
		// (get) Token: 0x0601A837 RID: 108599 RVA: 0x009492C7 File Offset: 0x009474C7
		// (set) Token: 0x0601A838 RID: 108600 RVA: 0x009492CF File Offset: 0x009474CF
		public long TaskAddress { get; set; }

		// Token: 0x170085D1 RID: 34257
		// (get) Token: 0x0601A839 RID: 108601 RVA: 0x009492D8 File Offset: 0x009474D8
		// (set) Token: 0x0601A83A RID: 108602 RVA: 0x009492E0 File Offset: 0x009474E0
		public SqlserverBrokerTaskIdempotentState TaskStateOld { get; set; }

		// Token: 0x170085D2 RID: 34258
		// (get) Token: 0x0601A83B RID: 108603 RVA: 0x009492E9 File Offset: 0x009474E9
		// (set) Token: 0x0601A83C RID: 108604 RVA: 0x009492F1 File Offset: 0x009474F1
		public int ScheduledTasks { get; set; }

		// Token: 0x170085D3 RID: 34259
		// (get) Token: 0x0601A83D RID: 108605 RVA: 0x009492FA File Offset: 0x009474FA
		// (set) Token: 0x0601A83E RID: 108606 RVA: 0x00949302 File Offset: 0x00947502
		public string TaskDescription { get; set; }

		// Token: 0x170085D4 RID: 34260
		// (get) Token: 0x0601A83F RID: 108607 RVA: 0x0094930B File Offset: 0x0094750B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_task_idempotent_invoke_end";
			}
		}

		// Token: 0x0601A840 RID: 108608 RVA: 0x00949314 File Offset: 0x00947514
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
				this.TaskStateOld = (SqlserverBrokerTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ScheduledTasks = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TaskDescription = value;
				return;
			default:
				return;
			}
		}
	}
}
