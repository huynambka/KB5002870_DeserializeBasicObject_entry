using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002355 RID: 9045
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RelinkAllButton : SPLinkButton
	{
		// Token: 0x0601628E RID: 90766 RVA: 0x0087B6E0 File Offset: 0x008798E0
		private static ViewToolBar GetParentToolbar(Control control)
		{
			Control control2 = control.Parent;
			while (control2 != null && !(control2 is HtmlForm))
			{
				if (control2 is ViewToolBar)
				{
					return (ViewToolBar)control2;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x0601628F RID: 90767 RVA: 0x0087B718 File Offset: 0x00879918
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextRelinkAll", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/relink.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextRelinkAllAK", new object[0]);
				}
				ViewToolBar parentToolbar;
				if (string.IsNullOrEmpty(base.OnClientClick) && (parentToolbar = RelinkAllButton.GetParentToolbar(this)) != null)
				{
					SPContext renderContext = parentToolbar.RenderContext;
					string webLayoutsFolder = SPUtility.GetWebLayoutsFolder(renderContext.Web);
					string text = ((!string.IsNullOrEmpty(renderContext.RootFolderUrl)) ? renderContext.Web.Site.MakeFullUrl(renderContext.RootFolderUrl) : renderContext.Web.Site.MakeFullUrl(renderContext.List.RootFolderUrl));
					base.OnClientClick = string.Concat(new object[]
					{
						"javascript:CoreInvoke('repairAllLinks','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						"','",
						renderContext.List.ID,
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(webLayoutsFolder),
						"'); return false;"
					});
				}
			}
		}
	}
}
