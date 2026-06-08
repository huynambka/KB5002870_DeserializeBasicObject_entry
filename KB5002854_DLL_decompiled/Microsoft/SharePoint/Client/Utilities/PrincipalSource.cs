using System;

namespace Microsoft.SharePoint.Client.Utilities;

[Flags]
public enum PrincipalSource
{
	None = 0,
	UserInfoList = 1,
	Windows = 2,
	MembershipProvider = 4,
	RoleProvider = 8,
	All = 0xF
}
