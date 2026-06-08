using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(ServerTypeId = "{00A20542-1D5C-4BC5-BDD4-D64D75144ADA}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MySiteDismissStatusText
{
	[ClientCallable]
	public static void DismissStatusText()
	{
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = profileLoader.GetUserProfile();
			if (userProfile != null)
			{
				MySiteFirstRunExperienceWebPart.SetO15FirstRunFlag(userProfile, 31);
			}
			else
			{
				ULS.SendTraceTag(2430166u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "DismissStatusText: user does not have a profile, can't permenantly dismiss status text");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2430167u, ULSCat.msoulscat_SPS_UserProfiles, ex);
			throw;
		}
	}
}
