using System;

namespace Microsoft.SharePoint.Webhooks;

[Serializable]
internal class SPWebhookWorkItemProperties
{
	public Guid SubscriptionId { get; set; }

	public string User { get; set; }

	public string Resource { get; set; }

	public int NumberOfRetries { get; set; }

	public Guid TenantId { get; set; }

	public string SiteUrl { get; set; }

	public Uri CallbackUri { get; set; }

	public string Context { get; set; }

	public DateTime ExpirationDateTime { get; set; }
}
