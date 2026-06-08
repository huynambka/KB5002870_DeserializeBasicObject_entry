using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[DataContract]
public enum UnifiedPolicyMonitoringStage
{
	[EnumMember]
	Notifying,
	[EnumMember]
	Notified,
	[EnumMember]
	Syncing,
	[EnumMember]
	Synced,
	[EnumMember]
	Applying,
	[EnumMember]
	Applied
}
