using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002356 RID: 9046
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MergeButton : SPLinkButton
	{
		// Token: 0x06016291 RID: 90769 RVA: 0x0087B888 File Offset: 0x00879A88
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

		// Token: 0x06016292 RID: 90770 RVA: 0x0087B8C0 File Offset: 0x00879AC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextMerge", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/merge.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextMergeAK", new object[0]);
				}
				ViewToolBar parentToolbar;
				if (string.IsNullOrEmpty(base.OnClientClick) && (parentToolbar = MergeButton.GetParentToolbar(this)) != null)
				{
					string documentTemplate = parentToolbar.RenderContext.List.ContentTypes[0].DocumentTemplate;
					string text = SPHttpUtility.EcmaScriptStringLiteralEncode(documentTemplate);
					string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(parentToolbar.RenderContext.Web.Url + '/' + SPResourcePath.GetDecodedUrlOrDefault(parentToolbar.RenderContext.List.RootFolder.Path));
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('combineDocuments','",
						SPUtility.MapToControl(parentToolbar.RenderContext.Web, text, ""),
						"','",
						text,
						"','",
						text2,
						"');return false;"
					});
				}
			}
		}
	}
}
