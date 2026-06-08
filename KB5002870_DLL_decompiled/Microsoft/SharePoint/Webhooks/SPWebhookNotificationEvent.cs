using System;
using System.Globalization;

namespace Microsoft.SharePoint.Webhooks;

[Serializable]
internal class SPWebhookNotificationEvent
{
	public Guid subscriptionId { get; private set; }

	public string clientState { get; private set; }

	public string expirationDateTime { get; private set; }

	public string resource { get; private set; }

	public Guid tenantId { get; private set; }

	public string siteUrl { get; private set; }

	public Guid webId { get; private set; }

	public SPWebhookNotificationEvent()
	{
	}

	public SPWebhookNotificationEvent(SPWebhookWorkItemProperties workItemProperties, Guid webId)
	{
		subscriptionId = workItemProperties.SubscriptionId;
		clientState = workItemProperties.Context;
		expirationDateTime = workItemProperties.ExpirationDateTime.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);
		resource = workItemProperties.Resource;
		tenantId = workItemProperties.TenantId;
		siteUrl = workItemProperties.SiteUrl;
		this.webId = webId;
	}
}
