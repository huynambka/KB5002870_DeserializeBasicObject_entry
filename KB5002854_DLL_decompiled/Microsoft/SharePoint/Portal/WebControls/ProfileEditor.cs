using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileEditor : ProfileUI
{
	public ProfileEditor()
	{
		base.ShowWarningIcon = true;
		base.RestrictUserEditable = true;
		base.ShowOnlyVisibleOnEditor = true;
		base.ShowOnlyEditable = false;
		base.MoveEditablePropertiesToTop = false;
		base.ShowSections = true;
		base.UseProfileStyles = true;
		base.IsEditMode = true;
		base.FirstPageElementId = "HBN100";
		base.ShowProfileName = false;
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			base.DefaultReturnUrl = UserProfileGlobal.GetUserProfileURL(string.Empty, string.Empty);
			base.OnInit(e);
			if (base.CompatibilityLevel >= 15)
			{
				base.ShowPrivacyWarningIcon = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890375u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileEditor: Unhandled exception inside OnInit: " + ex.ToString());
			throw;
		}
	}

	protected override void LoadSecurityCheck(object sender, EventArgs e)
	{
		if (objLoader != null && !objLoader.IsProfileEditableByMe && !objLoader.IsProfileAdmin)
		{
			objLoader.ErrorText = StringResourceManager.GetString((LocStringId)2003);
		}
		else if (objLoader != null && !objLoader.IsProfileEditableByMe && objLoader.IsProfileAdmin)
		{
			objLoader.ErrorText = StringResourceManager.GetString((LocStringId)2004);
		}
	}
}
