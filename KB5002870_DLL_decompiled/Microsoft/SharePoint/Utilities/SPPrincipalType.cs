using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "PrincipalType", ServerTypeId = "{c74ae150-6b15-4584-8d21-190f8560e84c}")]
[Flags]
[SubsetCallableType]
public enum SPPrincipalType
{
	None = 0,
	User = 1,
	DistributionList = 2,
	SecurityGroup = 4,
	SharePointGroup = 8,
	All = 0xF
}
