using System;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Flags]
public enum SPDlpAccessScope
{
	None = 0,
	InternalUsersOnly = 1,
	IncludeExternalUsers = 2
}
