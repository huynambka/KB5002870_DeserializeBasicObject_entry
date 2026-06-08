using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ICustomMapping
{
	void MapFrom(object listItem);

	void MapTo(object listItem);

	void Resolve(RefreshMode mode, object originalListItem, object databaseListItem);
}
