using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MyBraryFirstRunWebPart : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPWeb web = SPContext.Current.Web;
		UserProfile ownerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, web);
		if (ownerProfile == null)
		{
			ULS.SendTraceTag(5260689u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "MyBraryFirstRunWebPart: ownerProfile is null");
		}
		else if (ownerProfile.IsSelf)
		{
			MySiteFirstRunStatus mySiteFirstRunExperience = (MySiteFirstRunStatus)ownerProfile.MySiteFirstRunExperience;
			TagUserAsExperienced(web, ownerProfile, mySiteFirstRunExperience);
		}
	}

	private static void TagUserAsExperienced(SPWeb web, UserProfile ownerProfile, MySiteFirstRunStatus status)
	{
		if (!status.HasFlag(MySiteFirstRunStatus.ExperiencedUser))
		{
			SPReliabilityMonitorBase.WriteStartTag(5023584u, "User tagged as Experienced", null, default(Guid), (SPLogType)0);
			ownerProfile.MySiteFirstRunExperience |= 16;
			Helpers.RunWithAllowUnsafeUpdates(web, delegate
			{
				ownerProfile.Commit();
			});
			SPReliabilityMonitorBase.WriteSuccessTag(5023585u, "User tagged as Experienced", null, default(Guid), (SPLogType)0);
		}
	}
}
