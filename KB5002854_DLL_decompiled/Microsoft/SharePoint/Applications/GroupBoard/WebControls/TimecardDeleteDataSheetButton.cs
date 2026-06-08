using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimecardDeleteDataSheetButton : ToolBarMenuButton, IPostBackEventHandler
{
	private string ClientClickScript => "if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("TCConfirmDelete")) + "')){ " + Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty) + ";} return false;";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPLinkButton sPLinkButton = new SPLinkButton();
		sPLinkButton.ID = "TimecardDeleteDataSheetButton";
		sPLinkButton.Text = SPHttpUtility.HtmlEncode(Text);
		sPLinkButton.ToolTip = base.ToolTip;
		sPLinkButton.OnClientClick = ClientClickScript;
		sPLinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwtcsub.gif";
		sPLinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
		sPLinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
		sPLinkButton.Permissions = SPBasePermissions.AddListItems;
		sPLinkButton.PermissionContext = PermissionContext.CurrentList;
		sPLinkButton.RenderContext = base.RenderContext;
		sPLinkButton.RibbonCommand = "TimecardManageDelete";
		Controls.Add(sPLinkButton);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		SPList list = SPContext.Current.List;
		SPWeb web = SPContext.Current.Web;
		SPViewContext viewContext = SPContext.Current.ViewContext;
		if (web != null && list != null && viewContext != null)
		{
			viewContext.View.Delete();
			SPUtility.Redirect(list.DefaultViewUrl, SPRedirectFlags.Default, HttpContext.Current, string.Empty);
		}
	}
}
