using System.ComponentModel;
using System.Globalization;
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
public class TimecardNewDataSheetButton : ToolBarMenuButton, IPostBackEventHandler
{
	private string ClientClickScript => "if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("TCConfirmCreateDataSheet")) + "')){ " + Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty) + ";} return false;";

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
	protected override void CreateChildControls()
	{
		SPLinkButton sPLinkButton = new SPLinkButton();
		sPLinkButton.ID = "TimecardNewDataSheetButton";
		sPLinkButton.Text = SPHttpUtility.HtmlEncode(Text);
		sPLinkButton.ToolTip = base.ToolTip;
		sPLinkButton.OnClientClick = ClientClickScript;
		sPLinkButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwtcsub.gif";
		sPLinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
		sPLinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
		sPLinkButton.Permissions = SPBasePermissions.AddListItems;
		sPLinkButton.PermissionContext = PermissionContext.CurrentList;
		sPLinkButton.RenderContext = base.RenderContext;
		sPLinkButton.RibbonCommand = "TimecardManageCreate";
		sPLinkButton.AccessKey = base.AccessKey;
		Controls.Add(sPLinkButton);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		TimeCardDataSheetCreator timeCardDataSheetCreator = TimeCardDataSheetCreator.CreateCreator();
		timeCardDataSheetCreator.FillItem();
		timeCardDataSheetCreator.Create();
		SPView view = timeCardDataSheetCreator.View;
		string url = view.ParentList.Lists.Web.Url + "/" + view.Url + "?PageView=Personal&ShowWebPart=" + view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		SPUtility.Redirect(url, SPRedirectFlags.Default, HttpContext.Current, string.Empty);
	}
}
