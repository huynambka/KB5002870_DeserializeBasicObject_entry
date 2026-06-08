using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Flags]
public enum AccessScope
{
	[EnumMember]
	InternalUsersOnly = 1,
	[EnumMember]
	IncludeExternalUsers = 2
}
