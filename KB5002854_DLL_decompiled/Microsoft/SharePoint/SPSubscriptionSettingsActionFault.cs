using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPSubscriptionSettingsActionFault
{
	[DataMember]
	private SPSubscriptionSettingsActionFaultType m_faultType;

	[DataMember]
	private string m_message;

	internal SPSubscriptionSettingsActionFaultType FaultType => m_faultType;

	internal string Message => m_message;

	internal SPSubscriptionSettingsActionFault(SPSubscriptionSettingsActionFaultType type)
		: this(type, string.Empty)
	{
	}

	internal SPSubscriptionSettingsActionFault(SPSubscriptionSettingsActionFaultType type, string message)
	{
		m_faultType = type;
		m_message = message;
	}
}
