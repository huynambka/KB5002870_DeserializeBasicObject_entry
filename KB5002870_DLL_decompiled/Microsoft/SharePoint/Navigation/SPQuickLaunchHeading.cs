using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation;

[SubsetCallableType]
public enum SPQuickLaunchHeading
{
	Lists = 1003,
	Documents = 1004,
	Pictures = 1005,
	Discussions = 1006,
	Survey = 1007,
	Sites = 1026,
	PeopleAndGroups = 1027,
	Recent = 1033
}
