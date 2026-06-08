namespace Microsoft.SharePoint.FileSync;

internal class SyncSubscriptionCreationParameters
{
	public string ChannelUri { get; set; }

	public SubscriptionScenarioType ScenarioType { get; set; }

	public SubscriptionDestinationType DestinationType { get; set; }

	public int ExpirySecs { get; set; }

	public string SubscriptionId { get; set; }

	public string WebPushAppServerPublicKey { get; set; }
}
