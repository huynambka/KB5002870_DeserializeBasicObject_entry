using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4F RID: 10831
	internal sealed class SessionMgrWorkItemEnqueued : SqlDenaliExtendedEvent
	{
		// Token: 0x170082AA RID: 33450
		// (get) Token: 0x0601A176 RID: 106870 RVA: 0x00941E5F File Offset: 0x0094005F
		// (set) Token: 0x0601A177 RID: 106871 RVA: 0x00941E67 File Offset: 0x00940067
		public SqlserverSessionMgrWorkItemType Type { get; set; }

		// Token: 0x170082AB RID: 33451
		// (get) Token: 0x0601A178 RID: 106872 RVA: 0x00941E70 File Offset: 0x00940070
		// (set) Token: 0x0601A179 RID: 106873 RVA: 0x00941E78 File Offset: 0x00940078
		public SqlserverSessionMgrWorkItemPriority Priority { get; set; }

		// Token: 0x170082AC RID: 33452
		// (get) Token: 0x0601A17A RID: 106874 RVA: 0x00941E81 File Offset: 0x00940081
		// (set) Token: 0x0601A17B RID: 106875 RVA: 0x00941E89 File Offset: 0x00940089
		public DateTime CreationTime { get; set; }

		// Token: 0x170082AD RID: 33453
		// (get) Token: 0x0601A17C RID: 106876 RVA: 0x00941E92 File Offset: 0x00940092
		public override string EventName
		{
			get
			{
				return "sqlserver.session_mgr_work_item_enqueued";
			}
		}

		// Token: 0x0601A17D RID: 106877 RVA: 0x00941E9C File Offset: 0x0094009C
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
