using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003586 RID: 13702
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ImeTicketButton : ToolBarMenuButton
	{
		// Token: 0x1700A395 RID: 41877
		// (get) Token: 0x0601FDB5 RID: 130485 RVA: 0x00B0B178 File Offset: 0x00B09378
		// (set) Token: 0x0601FDB6 RID: 130486 RVA: 0x00B0B17B File Offset: 0x00B0937B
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

		// Token: 0x0601FDB7 RID: 130487 RVA: 0x00B0B184 File Offset: 0x00B09384
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, base.GetType(), "ImeTicketButton_" + this.ClientID))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "ImeTicketButton" + this.ClientID, this.GetScriptBlock());
			}
		}

		// Token: 0x0601FDB8 RID: 130488 RVA: 0x00B0B1E4 File Offset: 0x00B093E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPLinkButton splinkButton = new SPLinkButton();
			splinkButton.ID = "ToolBarButton_CreateWebTicket";
			splinkButton.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ImeTicketButtonTitle", new object[0]));
			splinkButton.ToolTip = SPResource.GetString("ImeTicketButtonDescription", new object[0]);
			splinkButton.OnClientClick = "javascript:imesync_" + this.ClientID + "(1);return false;";
			splinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
			splinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
			splinkButton.Permissions = SPBasePermissions.ViewListItems;
			splinkButton.PermissionContext = PermissionContext.CurrentFolder;
			splinkButton.RenderContext = base.RenderContext;
			splinkButton.RibbonCommand = "IMESync";
			this.Controls.Add(splinkButton);
		}

		// Token: 0x0601FDB9 RID: 130489 RVA: 0x00B0B298 File Offset: 0x00B09498
		private string GetScriptBlock()
		{
			string text = string.Empty;
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				"function imesync_",
				this.ClientID,
				"(refreshTiming){ var imexml = \"imesync:<IME><URL>",
				this.Web.Url,
				"</URL><List>",
				this.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture),
				"</List></IME>\";"
			});
			return text + "try { window.location.href = imexml; } catch(e) { alert('Could not re-write href!'); }}";
		}
	}
}
