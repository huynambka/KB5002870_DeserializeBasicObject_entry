using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPersonalPage
{
	bool IsProfileError { get; }

	bool IsPersonal { get; }

	SPSite PersonalSite { get; }

	SPWeb PersonalWeb { get; }

	UserProfile Profile { get; }

	UserProfile MyProfile { get; }

	string PersonalSiteUrl { get; }

	string PersonalSiteLayoutsUrl { get; }

	ProfilePropertyLoader ProfilePropertyLoader { get; }

	SPSite HostSite { get; }

	SPWeb HostWeb { get; }
}
