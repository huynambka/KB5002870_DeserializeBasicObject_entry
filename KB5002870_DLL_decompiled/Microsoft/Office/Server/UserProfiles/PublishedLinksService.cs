using System.Security.Permissions;
using System.Web.Services;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/PublishedLinksService", Description = "User Profile Service")]
public class PublishedLinksService : WebService
{
	internal static void EnsureUserProfileReadPermissions()
	{
	}

	[WebMethod]
	public ServerLink[] GetLinks()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string NormalizeLinkTitle(string linkTitle)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
