using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B04 RID: 11012
	internal sealed class BrokerTaskIdempotentSubmit : SqlExtendedEvent
	{
		// Token: 0x170085D5 RID: 34261
		// (get) Token: 0x0601A842 RID: 108610 RVA: 0x009493AB File Offset: 0x009475AB
		// (set) Token: 0x0601A843 RID: 108611 RVA: 0x009493B3 File Offset: 0x009475B3
		public SqlserverBrokerTaskIdempotentType TaskType { get; set; }

		// Token: 0x170085D6 RID: 34262
		// (get) Token: 0x0601A844 RID: 108612 RVA: 0x009493BC File Offset: 0x009475BC
		// (set) Token: 0x0601A845 RID: 108613 RVA: 0x009493C4 File Offset: 0x009475C4
		public long TaskAddress { get; set; }

		// Token: 0x170085D7 RID: 34263
		// (get) Token: 0x0601A846 RID: 108614 RVA: 0x009493CD File Offset: 0x009475CD
		// (set) Token: 0x0601A847 RID: 108615 RVA: 0x009493D5 File Offset: 0x009475D5
		public SqlserverBrokerTaskIdempotentState TaskStateOld { get; set; }

		// Token: 0x170085D8 RID: 34264
		// (get) Token: 0x0601A848 RID: 108616 RVA: 0x009493DE File Offset: 0x009475DE
		// (set) Token: 0x0601A849 RID: 108617 RVA: 0x009493E6 File Offset: 0x009475E6
		public int ScheduledTasks { get; set; }

		// Token: 0x170085D9 RID: 34265
		// (get) Token: 0x0601A84A RID: 108618 RVA: 0x009493EF File Offset: 0x009475EF
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_task_idempotent_submit";
			}
		}

		// Token: 0x0601A84B RID: 108619 RVA: 0x009493F8 File Offset: 0x009475F8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskType = (SqlserverBrokerTaskIdempotentType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TaskStateOld = (SqlserverBrokerTaskIdempotentState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ScheduledTasks = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
