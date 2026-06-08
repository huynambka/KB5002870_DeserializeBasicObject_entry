using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357E RID: 13694
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TimecardNewDataSheetButton : ToolBarMenuButton, IPostBackEventHandler
	{
		// Token: 0x1700A38B RID: 41867
		// (get) Token: 0x0601FD93 RID: 130451 RVA: 0x00B0A68C File Offset: 0x00B0888C
		private string ClientClickScript
		{
			get
			{
				return string.Concat(new string[]
				{
					"if (confirm('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("TCConfirmCreateDataSheet", new object[0])),
					"')){ ",
					this.Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty),
					";} return false;"
				});
			}
		}

		// Token: 0x0601FD94 RID: 130452 RVA: 0x00B0A6F4 File Offset: 0x00B088F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPLinkButton splinkButton = new SPLinkButton();
			splinkButton.ID = "TimecardNewDataSheetButton";
			splinkButton.Text = SPHttpUtility.HtmlEncode(this.Text);
			splinkButton.ToolTip = base.ToolTip;
			splinkButton.OnClientClick = this.ClientClickScript;
			splinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwtcsub.gif";
			splinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
			splinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
			splinkButton.Permissions = SPBasePermissions.AddListItems;
			splinkButton.PermissionContext = PermissionContext.CurrentList;
			splinkButton.RenderContext = base.RenderContext;
			splinkButton.RibbonCommand = "TimecardManageCreate";
			splinkButton.AccessKey = base.AccessKey;
			this.Controls.Add(splinkButton);
		}

		// Token: 0x1700A38C RID: 41868
		// (get) Token: 0x0601FD95 RID: 130453 RVA: 0x00B0A7A9 File Offset: 0x00B089A9
		// (set) Token: 0x0601FD96 RID: 130454 RVA: 0x00B0A7AC File Offset: 0x00B089AC
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FD97 RID: 130455 RVA: 0x00B0A7B8 File Offset: 0x00B089B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			TimeCardDataSheetCreator timeCardDataSheetCreator = TimeCardDataSheetCreator.CreateCreator();
			timeCardDataSheetCreator.FillItem();
			timeCardDataSheetCreator.Create();
			SPView view = timeCardDataSheetCreator.View;
			string text = string.Concat(new string[]
			{
				view.ParentList.Lists.Web.Url,
				"/",
				view.Url,
				"?PageView=Personal&ShowWebPart=",
				view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture)
			});
			SPUtility.Redirect(text, SPRedirectFlags.Default, HttpContext.Current, string.Empty);
		}
	}
}
