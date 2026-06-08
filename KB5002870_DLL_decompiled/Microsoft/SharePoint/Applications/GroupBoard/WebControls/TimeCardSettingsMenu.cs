using System.ComponentModel;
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
public class TimeCardSettingsMenu : ToolBarMenuButton
{
	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("ToolBarSettingsMenu"));

	protected override string DefaultTemplateName => "GroupBoardTimeCardSettingsMenu";

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	protected override void SetMenuItemProperties()
	{
		base.MenuTemplateControl.LargeIconMode = true;
		MenuItemTemplate menuItem = GetMenuItem("TimeCardSettings");
		if (menuItem != null)
		{
			string clientOnClickNavigateUrl = base.WebLayoutsPath + "TimecardSettings.aspx?List=" + base.ListIdForUrlKeyValue + "&Source=" + SPHttpUtility.UrlKeyValueEncode(Web.Site.MakeFullUrl(SPUtility.OriginalServerRelativeRequestUrl));
			menuItem.ClientOnClickNavigateUrl = clientOnClickNavigateUrl;
		}
		base.MenuControl.ID = "GroupBoardTimeCardSettingsMenu";
	}
}
