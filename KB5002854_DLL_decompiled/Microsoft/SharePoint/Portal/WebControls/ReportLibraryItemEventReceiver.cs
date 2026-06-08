using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReportLibraryItemEventReceiver : SPItemEventReceiver
{
	public override void ItemUpdating(SPItemEventProperties properties)
	{
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
	}
}
