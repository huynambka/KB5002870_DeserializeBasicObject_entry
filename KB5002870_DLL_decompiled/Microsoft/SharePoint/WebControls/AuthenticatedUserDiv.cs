using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AuthenticatedUserDiv : SPControl
{
	internal string authenticatedStyle;

	public string AuthenticatedStyle
	{
		get
		{
			return authenticatedStyle;
		}
		set
		{
			authenticatedStyle = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (DeltaPage.IsRenderingDelta(Page))
		{
			if (SPContext.Current != null && SPUtilityInternal.IsUserAuthenticated)
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(Page), "cssUpdate", "SetElementStyle('" + ClientID + "', '" + AuthenticatedStyle + "');");
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(this, typeof(CssLink), "cssUpdate", "SetElementStyle('" + ClientID + "', '');");
			}
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("AuthenticatedUserDiv Control Render"))
		{
			writer.Write("<div id=\"" + ClientID + "\" class=\"");
			if (SPContext.Current != null && SPUtilityInternal.IsUserAuthenticated)
			{
				writer.Write(AuthenticatedStyle);
			}
			writer.Write("\">");
			base.Render(writer);
			writer.Write("</div>");
		}
	}
}
