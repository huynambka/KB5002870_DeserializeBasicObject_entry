using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "PrincipalSource", ServerTypeId = "{fb45d8db-3caf-4062-b9e7-6b0b6c6c4d7d}")]
[Flags]
[SubsetCallableType]
public enum SPPrincipalSource
{
	None = 0,
	UserInfoList = 1,
	Windows = 2,
	MembershipProvider = 4,
	RoleProvider = 8,
	All = 0xF
}
