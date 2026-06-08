using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSimpleSiteLink : HyperLink
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPWeb web = SPContext.Current.Web;
		base.NavigateUrl = web.ServerRelativeUrl;
		ToolTip = web.Title;
		if (DeltaPage.IsRenderingDelta(Page))
		{
			base.Attributes["onclick"] = "if (typeof(SPUpdatePage) !== 'undefined') return SPUpdatePage(slNavUrl);";
		}
		string function = "ctrl.href = slNavUrl;";
		SPPageContentManager.RegisterStartupScript(Page, typeof(SPSimpleSiteLink), "smpsl", "var slNavUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.NavigateUrl) + "';");
		MdsChromeControl.RegisterPageUpdateOnLoad(this);
		MdsChromeControl.RegisterPageUpdateFunction(function, this);
		base.OnPreRender(e);
	}
}
