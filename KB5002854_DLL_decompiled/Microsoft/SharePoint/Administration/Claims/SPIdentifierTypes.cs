using System;

namespace Microsoft.SharePoint.Administration.Claims;

[Flags]
public enum SPIdentifierTypes
{
	WindowsSamAccountName = 1,
	WindowsSecurityGroupName = 2,
	WindowsSecurityGroupSid = 3,
	FormsUser = 4,
	FormsRole = 5,
	EncodedClaim = 6
}
