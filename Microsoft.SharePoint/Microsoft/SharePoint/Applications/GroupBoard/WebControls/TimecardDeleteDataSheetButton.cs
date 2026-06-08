using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357D RID: 13693
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TimecardDeleteDataSheetButton : ToolBarMenuButton, IPostBackEventHandler
	{
		// Token: 0x1700A38A RID: 41866
		// (get) Token: 0x0601FD8F RID: 130447 RVA: 0x00B0A514 File Offset: 0x00B08714
		private string ClientClickScript
		{
			get
			{
				return string.Concat(new string[]
				{
					"if (confirm('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("TCConfirmDelete", new object[0])),
					"')){ ",
					this.Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty),
					";} return false;"
				});
			}
		}

		// Token: 0x0601FD90 RID: 130448 RVA: 0x00B0A57C File Offset: 0x00B0877C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPLinkButton splinkButton = new SPLinkButton();
			splinkButton.ID = "TimecardDeleteDataSheetButton";
			splinkButton.Text = SPHttpUtility.HtmlEncode(this.Text);
			splinkButton.ToolTip = base.ToolTip;
			splinkButton.OnClientClick = this.ClientClickScript;
			splinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwtcsub.gif";
			splinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
			splinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
			splinkButton.Permissions = SPBasePermissions.AddListItems;
			splinkButton.PermissionContext = PermissionContext.CurrentList;
			splinkButton.RenderContext = base.RenderContext;
			splinkButton.RibbonCommand = "TimecardManageDelete";
			this.Controls.Add(splinkButton);
		}

		// Token: 0x0601FD91 RID: 130449 RVA: 0x00B0A628 File Offset: 0x00B08828
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			SPList list = SPContext.Current.List;
			SPWeb web = SPContext.Current.Web;
			SPViewContext viewContext = SPContext.Current.ViewContext;
			if (web == null || list == null || viewContext == null)
			{
				return;
			}
			viewContext.View.Delete();
			SPUtility.Redirect(list.DefaultViewUrl, SPRedirectFlags.Default, HttpContext.Current, string.Empty);
		}
	}
}
