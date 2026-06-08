using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A50 RID: 10832
	internal sealed class SessionMgrWorkItemStartExecution : SqlDenaliExtendedEvent
	{
		// Token: 0x170082AE RID: 33454
		// (get) Token: 0x0601A17F RID: 106879 RVA: 0x00941EFB File Offset: 0x009400FB
		// (set) Token: 0x0601A180 RID: 106880 RVA: 0x00941F03 File Offset: 0x00940103
		public SqlserverSessionMgrWorkItemType Type { get; set; }

		// Token: 0x170082AF RID: 33455
		// (get) Token: 0x0601A181 RID: 106881 RVA: 0x00941F0C File Offset: 0x0094010C
		// (set) Token: 0x0601A182 RID: 106882 RVA: 0x00941F14 File Offset: 0x00940114
		public SqlserverSessionMgrWorkItemPriority Priority { get; set; }

		// Token: 0x170082B0 RID: 33456
		// (get) Token: 0x0601A183 RID: 106883 RVA: 0x00941F1D File Offset: 0x0094011D
		// (set) Token: 0x0601A184 RID: 106884 RVA: 0x00941F25 File Offset: 0x00940125
		public DateTime CreationTime { get; set; }

		// Token: 0x170082B1 RID: 33457
		// (get) Token: 0x0601A185 RID: 106885 RVA: 0x00941F2E File Offset: 0x0094012E
		public override string EventName
		{
			get
			{
				return "sqlserver.session_mgr_work_item_start_execution";
			}
		}

		// Token: 0x0601A186 RID: 106886 RVA: 0x00941F38 File Offset: 0x00940138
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
