using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(UserControlContainerDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class Welcome : UserControl
{
	protected PersonalActions ExplicitLogout;

	protected ApplicationPageLink ExplicitLogin;

	public bool RenderDataOnly { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (HttpContext.Current.User.Identity.IsAuthenticated)
		{
			ExplicitLogout.Visible = true;
			ExplicitLogout.MenuControl.Visible = !RenderDataOnly;
			return;
		}
		ExplicitLogin.Visible = !RenderDataOnly;
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ExplicitLogin.Attributes.CssStyle.Add("display", "inline-block");
			ExplicitLogin.CssClass = "ms-signInLink";
		}
		else
		{
			ExplicitLogin.Attributes.CssStyle.Add("display", "inline");
			ExplicitLogin.CssClass = "s4-signInLink";
		}
	}
}
