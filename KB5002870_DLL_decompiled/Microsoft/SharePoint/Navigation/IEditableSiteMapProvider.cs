using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IEditableSiteMapProvider
{
	bool IsEditable { get; }

	string EditLinksAlternateAction { get; }

	int MaximumSupportedNodeDepth { get; }

	EditableAspMenuState GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties);

	void SaveUpdatedMenuState(EditableAspMenuState newState);
}
