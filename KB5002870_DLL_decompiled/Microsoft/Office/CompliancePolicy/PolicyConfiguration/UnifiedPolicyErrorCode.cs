using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public enum UnifiedPolicyErrorCode
{
	[EnumMember]
	Unknown = -1,
	[EnumMember]
	Success = 0,
	[EnumMember]
	InternalError = 1,
	[EnumMember]
	FailedToOpenContainer = 16777217,
	[EnumMember]
	SiteInReadonlyOrNotAccessible = 16777218,
	[EnumMember]
	SiteOutOfQuota = 16777219,
	[EnumMember]
	PolicyNotifyError = 16777223,
	[EnumMember]
	PolicySyncTimeout = 16777224,
	[EnumMember]
	AccountIsDeleted = 16777225,
	[EnumMember]
	PolicyRuleInvalid = 16777226,
	[EnumMember]
	PolicyDefinitionInvalid = 16777227
}
