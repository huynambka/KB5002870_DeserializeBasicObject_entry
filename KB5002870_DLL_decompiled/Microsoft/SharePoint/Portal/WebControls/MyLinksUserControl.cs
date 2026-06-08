using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MyLinksUserControl : UserControl, IDesignTimeHtmlProvider
{
	protected MyLinksMenuControl MyLinksMenu;

	protected Literal hlMySiteSpacer;

	protected override void OnPreRender(EventArgs e)
	{
		SetControl();
		base.OnPreRender(e);
	}

	private static bool ShouldBeVisible()
	{
		try
		{
			if (SPServiceContext.Current == (SPServiceContext)null || (SPPersistedObject)(object)UserProfileApplicationProxy.GetProxy(SPServiceContext.Current) == (SPPersistedObject)null)
			{
				return false;
			}
			PrivacyPolicyManager privacyPolicy = ProfileLoader.GetProfileLoader().GetUserProfileManager().GetPrivacyPolicy();
			if (privacyPolicy[PrivacyPolicyIdConstants.MyLinksOnMySite].PrivacyPolicy == PrivacyPolicy.Disabled)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593956u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MyLinksUserControl: Error on prerender: {0}.", ex);
			return false;
		}
		return true;
	}

	protected void SetControl()
	{
		bool visible = (Visible = ShouldBeVisible());
		((Control)(object)MyLinksMenu).Visible = visible;
	}

	public string GetDesignTimeHtml()
	{
		SetControl();
		return ((SPControl)MyLinksMenu).GetDesignTimeHtml();
	}
}
