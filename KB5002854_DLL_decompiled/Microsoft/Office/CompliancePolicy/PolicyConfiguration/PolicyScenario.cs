using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[DataContract]
public enum PolicyScenario
{
	[EnumMember]
	Retention,
	[EnumMember]
	Hold,
	[EnumMember]
	Dlp,
	[EnumMember]
	DeviceSettings,
	[EnumMember]
	AuditSettings,
	[EnumMember]
	DeviceConditionalAccess,
	[EnumMember]
	DeviceTenantConditionalAccess,
	[EnumMember]
	AuditSingleEventAlert,
	[EnumMember]
	CaseHold,
	[EnumMember]
	ComplianceTag,
	[EnumMember]
	AggregationAlert,
	[EnumMember]
	ProtectionAlert,
	[EnumMember]
	SupervisoryReview,
	[EnumMember]
	AuditProtectionAlert,
	[EnumMember]
	Event,
	[EnumMember]
	EventType,
	[EnumMember]
	MailProtectionService,
	[EnumMember]
	AuditProtectionService
}
