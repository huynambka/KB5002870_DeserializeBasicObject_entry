using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ListItemWrapper
{
	internal abstract SPListItem ListItem { get; }

	internal abstract void Initialize(SPListItem listItem);

	internal abstract void Initialize(SPListItem listItem, bool isNew);
}
