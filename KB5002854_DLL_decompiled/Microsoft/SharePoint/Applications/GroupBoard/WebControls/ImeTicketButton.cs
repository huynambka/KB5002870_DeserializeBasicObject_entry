using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImeTicketButton : ToolBarMenuButton
{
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "ImeTicketButton_" + ClientID))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "ImeTicketButton" + ClientID, GetScriptBlock());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPLinkButton sPLinkButton = new SPLinkButton();
		sPLinkButton.ID = "ToolBarButton_CreateWebTicket";
		sPLinkButton.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("ImeTicketButtonTitle"));
		sPLinkButton.ToolTip = SPResource.GetString("ImeTicketButtonDescription");
		sPLinkButton.OnClientClick = "javascript:imesync_" + ClientID + "(1);return false;";
		sPLinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
		sPLinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
		sPLinkButton.Permissions = SPBasePermissions.ViewListItems;
		sPLinkButton.PermissionContext = PermissionContext.CurrentFolder;
		sPLinkButton.RenderContext = base.RenderContext;
		sPLinkButton.RibbonCommand = "IMESync";
		Controls.Add(sPLinkButton);
	}

	private string GetScriptBlock()
	{
		string empty = string.Empty;
		string text = empty;
		empty = text + "function imesync_" + ClientID + "(refreshTiming){ var imexml = \"imesync:<IME><URL>" + Web.Url + "</URL><List>" + List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) + "</List></IME>\";";
		return empty + "try { window.location.href = imexml; } catch(e) { alert('Could not re-write href!'); }}";
	}
}
