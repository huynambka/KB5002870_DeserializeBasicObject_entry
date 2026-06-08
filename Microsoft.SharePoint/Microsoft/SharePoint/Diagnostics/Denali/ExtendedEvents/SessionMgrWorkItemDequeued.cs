using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4D RID: 10829
	internal sealed class SessionMgrWorkItemDequeued : SqlDenaliExtendedEvent
	{
		// Token: 0x170082A2 RID: 33442
		// (get) Token: 0x0601A164 RID: 106852 RVA: 0x00941D29 File Offset: 0x0093FF29
		// (set) Token: 0x0601A165 RID: 106853 RVA: 0x00941D31 File Offset: 0x0093FF31
		public SqlserverSessionMgrWorkItemType Type { get; set; }

		// Token: 0x170082A3 RID: 33443
		// (get) Token: 0x0601A166 RID: 106854 RVA: 0x00941D3A File Offset: 0x0093FF3A
		// (set) Token: 0x0601A167 RID: 106855 RVA: 0x00941D42 File Offset: 0x0093FF42
		public SqlserverSessionMgrWorkItemPriority Priority { get; set; }

		// Token: 0x170082A4 RID: 33444
		// (get) Token: 0x0601A168 RID: 106856 RVA: 0x00941D4B File Offset: 0x0093FF4B
		// (set) Token: 0x0601A169 RID: 106857 RVA: 0x00941D53 File Offset: 0x0093FF53
		public DateTime CreationTime { get; set; }

		// Token: 0x170082A5 RID: 33445
		// (get) Token: 0x0601A16A RID: 106858 RVA: 0x00941D5C File Offset: 0x0093FF5C
		public override string EventName
		{
			get
			{
				return "sqlserver.session_mgr_work_item_dequeued";
			}
		}

		// Token: 0x0601A16B RID: 106859 RVA: 0x00941D64 File Offset: 0x0093FF64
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
