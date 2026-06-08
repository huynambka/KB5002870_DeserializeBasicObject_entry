using System;

namespace Microsoft.SharePoint.FileSync;

internal class SyncSubscriptionResult
{
	public string SubscriptionId { get; private set; }

	public string ChannelUri { get; private set; }

	public string SubscriptionIdUri { get; private set; }

	public int SecondsToExpiry { get; private set; }

	public SubscriptionScenarioType ScenarioType { get; private set; }

	public SubscriptionDestinationType DestinationType { get; private set; }

	public DateTime Submitted { get; private set; }

	public DateTime Expires { get; private set; }

	public SyncSubscriptionResult(string SubscriptionId, string channelUri, string SubscriptionIdUri, SubscriptionScenarioType type, SubscriptionDestinationType DestinationType, DateTime submitted, DateTime expires, int SecondsToExpiry)
	{
		this.SubscriptionId = SubscriptionId;
		ChannelUri = channelUri;
		ScenarioType = type;
		this.DestinationType = DestinationType;
		Submitted = submitted;
		Expires = expires;
		this.SecondsToExpiry = SecondsToExpiry;
		this.SubscriptionIdUri = SubscriptionIdUri;
	}
}
