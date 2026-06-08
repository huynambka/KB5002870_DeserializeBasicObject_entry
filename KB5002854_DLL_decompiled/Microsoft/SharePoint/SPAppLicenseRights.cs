using System;

namespace Microsoft.SharePoint;

[Flags]
public enum SPAppLicenseRights
{
	None = 0,
	UserAllotment = 1,
	ManageRights = 2
}
