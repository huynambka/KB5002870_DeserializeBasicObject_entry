using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "LicenseErrorType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum LicenseErrorType
{
	[EnumMember]
	MutuallyExclusiveViolation,
	[EnumMember]
	DependencyViolation,
	[EnumMember]
	ProhibitedInUsageLocationViolation,
	[EnumMember]
	RestrictedInUsageLocationViolation,
	[EnumMember]
	OnPremiseMailboxViolation,
	[EnumMember]
	Other
}
