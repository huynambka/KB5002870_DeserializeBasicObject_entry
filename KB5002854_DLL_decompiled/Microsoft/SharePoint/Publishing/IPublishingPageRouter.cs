using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IPublishingPageRouter
{
	bool RoutePublishingPage(PublishingPage originalPage, string checkinComment, out string finalDestination);
}
