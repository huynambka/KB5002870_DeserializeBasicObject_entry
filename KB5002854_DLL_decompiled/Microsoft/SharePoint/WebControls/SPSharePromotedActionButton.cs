using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSharePromotedActionButton : SPPromotedActionButton
{
	private const string c_onclickscript = "EnsureScriptFunc('sharing.js', 'DisplaySharingDialog', function(){{DisplaySharingDialog('{0}')}}); return false;";

	internal static readonly Guid checkClientRenderlKillSwitch = new Guid("312D46CB-4127-4A18-9924-19B50077F90D");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPKillSwitch.IsActivated(checkClientRenderlKillSwitch, "3/23/2017", "Return if ClientRender") || !(Page is DeltaPage { IsClientRender: not false }))
		{
			ThemeKey = "spcommon";
			ImageUrl = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
			OffsetX = 200;
			OffsetY = 48;
			HoverOffsetX = 91;
			HoverOffsetY = 232;
			Width = 16;
			Height = 16;
			Text = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonText");
			AlternateText = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonAltText");
			ToolTip = SPResource.GetString(CultureInfo.CurrentUICulture, "ShareActionButtonTooltip");
			ID = "site_share_button";
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if ((SPAccessRequestsUtility.CanUserShareWeb(contextWeb) || SPAccessRequestsUtility.CanUserForwardWeb(contextWeb)) && !SPUtility.IsGroupWeb(contextWeb))
			{
				OnClientClick = string.Format(CultureInfo.InvariantCulture, "EnsureScriptFunc('sharing.js', 'DisplaySharingDialog', function(){{DisplaySharingDialog('{0}')}}); return false;", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(contextWeb.ServerRelativeUrl) });
			}
			else
			{
				Visible = false;
			}
			Page.Items[typeof(SPSharePromotedActionButton)] = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPSharePromotedActionButton GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPSharePromotedActionButton)] as SPSharePromotedActionButton;
	}
}
