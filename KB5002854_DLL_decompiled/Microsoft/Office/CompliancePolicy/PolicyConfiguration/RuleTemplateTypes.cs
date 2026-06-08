using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[DataContract]
public enum RuleTemplateTypes
{
	[EnumMember]
	RecordManagement
}
