using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageInstrumentationControl : Control
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		PageImpressionManager.GetCurrent(Page)?.RegisterClientScripts(Page);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		PageImpressionManager.GetCurrent(Page)?.AddMapAndWriteData(Page, writer);
		base.Render(writer);
	}
}
