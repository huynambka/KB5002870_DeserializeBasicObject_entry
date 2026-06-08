using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001ED RID: 493
	internal class ActivityCreationAttributes
	{
		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x001C3687 File Offset: 0x001C1887
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x001C368F File Offset: 0x001C188F
		internal ActivityCreationResult CreationResult { get; set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x001C3698 File Offset: 0x001C1898
		// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x001C36A0 File Offset: 0x001C18A0
		internal string ActivityId { get; set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x001C36A9 File Offset: 0x001C18A9
		// (set) Token: 0x06001BCA RID: 7114 RVA: 0x001C36B1 File Offset: 0x001C18B1
		internal DateTime ActivityTime { get; set; }

		// Token: 0x06001BCB RID: 7115 RVA: 0x001C36BA File Offset: 0x001C18BA
		internal ActivityCreationAttributes()
		{
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x001C36C4 File Offset: 0x001C18C4
		internal ActivityCreationAttributes(DateTime activityTime, long activityIdSqlField)
		{
			SPActivityToken spactivityToken = new SPActivityToken(activityTime, activityIdSqlField);
			this.ActivityId = spactivityToken.ToString();
			this.ActivityTime = activityTime;
			this.CreationResult = ActivityCreationResult.Created;
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x001C36FC File Offset: 0x001C18FC
		internal ActivityCreationAttributes(DateTime activityTime, string activityId)
		{
			ClientActivityToken clientActivityToken = new ClientActivityToken(activityTime, activityId);
			this.ActivityId = clientActivityToken.ToString();
			this.ActivityTime = activityTime;
			this.CreationResult = ActivityCreationResult.Created;
		}
	}
}
