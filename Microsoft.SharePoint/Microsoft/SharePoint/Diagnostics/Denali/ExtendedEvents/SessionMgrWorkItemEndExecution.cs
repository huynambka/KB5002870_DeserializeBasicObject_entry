using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4E RID: 10830
	internal sealed class SessionMgrWorkItemEndExecution : SqlDenaliExtendedEvent
	{
		// Token: 0x170082A6 RID: 33446
		// (get) Token: 0x0601A16D RID: 106861 RVA: 0x00941DC3 File Offset: 0x0093FFC3
		// (set) Token: 0x0601A16E RID: 106862 RVA: 0x00941DCB File Offset: 0x0093FFCB
		public SqlserverSessionMgrWorkItemType Type { get; set; }

		// Token: 0x170082A7 RID: 33447
		// (get) Token: 0x0601A16F RID: 106863 RVA: 0x00941DD4 File Offset: 0x0093FFD4
		// (set) Token: 0x0601A170 RID: 106864 RVA: 0x00941DDC File Offset: 0x0093FFDC
		public SqlserverSessionMgrWorkItemPriority Priority { get; set; }

		// Token: 0x170082A8 RID: 33448
		// (get) Token: 0x0601A171 RID: 106865 RVA: 0x00941DE5 File Offset: 0x0093FFE5
		// (set) Token: 0x0601A172 RID: 106866 RVA: 0x00941DED File Offset: 0x0093FFED
		public DateTime CreationTime { get; set; }

		// Token: 0x170082A9 RID: 33449
		// (get) Token: 0x0601A173 RID: 106867 RVA: 0x00941DF6 File Offset: 0x0093FFF6
		public override string EventName
		{
			get
			{
				return "sqlserver.session_mgr_work_item_end_execution";
			}
		}

		// Token: 0x0601A174 RID: 106868 RVA: 0x00941E00 File Offset: 0x00940000
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Type = (SqlserverSessionMgrWorkItemType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Priority = (SqlserverSessionMgrWorkItemPriority)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
