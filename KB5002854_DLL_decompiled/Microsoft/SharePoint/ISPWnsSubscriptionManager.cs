using System;

namespace Microsoft.SharePoint;

internal interface ISPWnsSubscriptionManager
{
	void DeleteSubscription(Guid databaseId, Guid siteId, Guid alertId, int userId);

	void SetChannelTimeout(Guid siteId, Guid webId, Guid alertId, string channelTimeout);
}
