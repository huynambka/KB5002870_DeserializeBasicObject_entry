using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RelinkAllButton : SPLinkButton
{
	private static ViewToolBar GetParentToolbar(Control control)
	{
		Control parent = control.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is ViewToolBar)
			{
				return (ViewToolBar)parent;
			}
			parent = parent.Parent;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextRelinkAll"));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/relink.gif");
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("ButtonTextRelinkAllAK");
			}
			ViewToolBar parentToolbar;
			if (string.IsNullOrEmpty(base.OnClientClick) && (parentToolbar = GetParentToolbar(this)) != null)
			{
				SPContext renderContext = parentToolbar.RenderContext;
				string webLayoutsFolder = SPUtility.GetWebLayoutsFolder(renderContext.Web);
				string scriptLiteralToEncode = ((!string.IsNullOrEmpty(renderContext.RootFolderUrl)) ? renderContext.Web.Site.MakeFullUrl(renderContext.RootFolderUrl) : renderContext.Web.Site.MakeFullUrl(renderContext.List.RootFolderUrl));
				base.OnClientClick = string.Concat("javascript:CoreInvoke('repairAllLinks','", SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), "','", renderContext.List.ID, "','", SPHttpUtility.EcmaScriptStringLiteralEncode(webLayoutsFolder), "'); return false;");
			}
		}
	}
}
