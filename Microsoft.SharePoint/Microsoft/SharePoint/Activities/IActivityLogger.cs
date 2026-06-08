using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200025D RID: 605
	internal interface IActivityLogger
	{
		// Token: 0x06001EE6 RID: 7910
		void LogHashtagActivity(SPListItem listItem, string hashtagValue);

		// Token: 0x06001EE7 RID: 7911
		void LogSpotlightActivity(SPListItem listItem);

		// Token: 0x06001EE8 RID: 7912
		void LogCommentActivity(SPListItem listItem);
	}
}
