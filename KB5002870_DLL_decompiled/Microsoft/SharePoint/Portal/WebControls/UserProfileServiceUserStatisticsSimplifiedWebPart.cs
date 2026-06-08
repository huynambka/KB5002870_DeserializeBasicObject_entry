using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileServiceUserStatisticsSimplifiedWebPart : UserProfileServiceUserStatisticsWebPart
{
	protected override bool DoesHideOrgSection()
	{
		return true;
	}
}
