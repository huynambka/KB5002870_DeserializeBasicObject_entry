using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPHierarchyData
{
	string Name { get; }

	string EncodedName { get; }

	string ImageUrl { get; }

	string NavigateUrl { get; }

	string ServerRelativeUrl { get; }

	bool IsContextListNode { get; }
}
