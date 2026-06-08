using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SwitchToAuthoringModeAction : ConsoleAction
{
	private const string OriginalEditMenuItem = "MenuItem_EditPage";

	private readonly bool forceSwitchToEditMode;

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.InSharedView | AuthoringStates.IsFormPageFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl
	{
		get
		{
			SPPageStateControl current = SPPageStateControl.GetCurrent(Page);
			string text = "";
			if (current is PublishingPageStateControl publishingPageStateControl && publishingPageStateControl.GetCommandHandler((TransitionCommandHandler)3) is PublishingPageEditHandler publishingPageEditHandler)
			{
				text = publishingPageEditHandler.GenerateHandlingCommand(forceSwitchToEditMode);
			}
			if (string.IsNullOrEmpty(text) && current != null)
			{
				text = current.GetClientSideCommandAction((TransitionCommandHandler)3);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return "javascript:" + text;
			}
			ToolBarMenuButton menuControl = ToolBarMenuButton.GetMenuControl((Control)this);
			if (menuControl != null)
			{
				MenuItemTemplate menuItem = menuControl.GetMenuItem("MenuItem_EditPage");
				if (menuItem != null && !string.IsNullOrEmpty(menuItem.ClientOnClickNavigateUrl))
				{
					return menuItem.ClientOnClickNavigateUrl.Replace("\\'", "'");
				}
			}
			return "javascript:";
		}
	}

	public SwitchToAuthoringModeAction()
		: this(forceEditMode: false)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			DisplayText = (string)HttpContext.GetGlobalResourceObject("wss", "siteactions_editpage15", CultureInfo.CurrentUICulture);
		}
		else
		{
			DisplayText = (string)HttpContext.GetGlobalResourceObject("cms", "siteactions_editpage_displaytext", CultureInfo.CurrentUICulture);
		}
		Description = (string)HttpContext.GetGlobalResourceObject("cms", "siteactions_editpage_description", CultureInfo.CurrentUICulture);
	}

	internal SwitchToAuthoringModeAction(bool forceEditMode)
	{
		DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("SwitchToAuthoringMode"));
		forceSwitchToEditMode = forceEditMode;
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (Page is WikiEditPage || ConsoleNode.IsValidStateForNode(AuthoringStates.PageHasCustomizableZonesFalse | AuthoringStates.PageHasFieldControlsFalse, currentState))
		{
			return false;
		}
		return base.IsCurrentlyEnabled(currentState);
	}
}
