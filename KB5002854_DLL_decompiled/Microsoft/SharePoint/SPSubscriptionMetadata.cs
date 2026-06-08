using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPSubscriptionMetadata
{
	[DataMember]
	private string m_name;

	[DataMember]
	private Guid m_subscriptionId;

	internal string Name => m_name;

	internal Guid SubscriptionId => m_subscriptionId;

	internal SPSubscriptionMetadata()
	{
	}

	internal SPSubscriptionMetadata(SPSiteSubscriptionMetadata metadata)
	{
		m_name = metadata.Name;
		m_subscriptionId = metadata.SubscriptionId;
	}

	internal SPSubscriptionMetadata(string name, Guid subscriptionId)
	{
		m_name = name;
		m_subscriptionId = subscriptionId;
	}
}
