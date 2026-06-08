using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200022C RID: 556
	internal interface INotificationService
	{
		// Token: 0x06001D7B RID: 7547
		void Notify(SPFile spFile, string clientId, string created, string contentId, string serverId, CommentFacet comment);

		// Token: 0x06001D7C RID: 7548
		void Notify(SPActivityObject activityObj, string activityId);
	}
}
