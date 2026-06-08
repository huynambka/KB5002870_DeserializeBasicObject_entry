using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleType")]
[SubsetCallableTreatAsExternalType]
public enum SPRoleType
{
	None = 0,
	Guest = 1,
	Reader = 2,
	Contributor = 3,
	WebDesigner = 4,
	Administrator = 5,
	Editor = 6,
	Reviewer = 7,
	RestrictedReader = 8,
	System = 255
}
