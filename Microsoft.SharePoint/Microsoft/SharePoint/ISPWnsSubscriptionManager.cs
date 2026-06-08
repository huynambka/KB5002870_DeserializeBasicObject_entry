using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200173E RID: 5950
	internal interface ISPWnsSubscriptionManager
	{
		// Token: 0x0600F649 RID: 63049
		void DeleteSubscription(Guid databaseId, Guid siteId, Guid alertId, int userId);

		// Token: 0x0600F64A RID: 63050
		void SetChannelTimeout(Guid siteId, Guid webId, Guid alertId, string channelTimeout);
	}
}
