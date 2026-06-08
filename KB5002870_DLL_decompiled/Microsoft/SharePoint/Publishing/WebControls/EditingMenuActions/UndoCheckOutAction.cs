using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UndoCheckOutAction : ConsoleAction
{
	private const string UndoCheckOutPostBackEventArgument = "undoCheckOutPage";

	public override AuthoringStates RequiredStates => AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsCheckedOutToCurrentUserTrue | AuthoringStates.InSharedView | AuthoringStates.CheckedInVersionExistsTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UndoCheckoutConfirmation"))) + "')) {" + Page.ClientScript.GetPostBackEventReference(this, "undoCheckOutPage") + "}";

	public UndoCheckOutAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UndoCheckOut"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0058: Expected O, but got Unknown
		if (!(eventArgument == "undoCheckOutPage"))
		{
			return;
		}
		try
		{
			ConsoleUtilities.ContextualFile.UndoCheckOut();
			ULS.SendTraceTag(929459312u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Checkout undone for current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459313u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to undo page checkout: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "undoCheckOutErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
