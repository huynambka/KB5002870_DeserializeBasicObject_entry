using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BlogListEventReceiver : SPItemEventReceiver
{
	public override void ItemAdded(SPItemEventProperties properties)
	{
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
	}
}
