using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SwitchToPublishedModeAction : ConsoleAction
{
	private const string SwitchToPublishedPostBackEventArgument = "switchToPublished";

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeTrue | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.IsFormPageFalse;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "switchToPublished");

	public SwitchToPublishedModeAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SwitchToPublishedMode"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		if (ConsoleNode.IsValidStateForNode(AuthoringStates.SaveConflictExistsFalse | AuthoringStates.InWebPartDesignModeTrue, currentState2))
		{
			return true;
		}
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_008a: Expected O, but got Unknown
		if (!(eventArgument == "switchToPublished"))
		{
			return;
		}
		try
		{
			if (EnsureItemSavedIfEditMode(forceSave: false))
			{
				ULS.SendTraceTag(929459577u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page saved: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ULS.SendTraceTag(929459578u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Switched to page Review mode: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459760u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to save page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "savePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
