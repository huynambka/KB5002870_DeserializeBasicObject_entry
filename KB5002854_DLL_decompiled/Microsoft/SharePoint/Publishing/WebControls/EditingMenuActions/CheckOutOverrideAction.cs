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
public sealed class CheckOutOverrideAction : ConsoleAction
{
	private const string OverrideCheckOutPostBackEventArgument = "overrideCheckout";

	public override SPBasePermissions UserRights => (SPBasePermissions)260;

	public override AuthoringStates RequiredStates => AuthoringStates.CheckedOutVersionExistsTrue | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsCheckedOutToCurrentUserFalse;

	public override string NavigateUrl => "javascript:if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UndoCheckoutConfirmation"))) + "')) {" + Page.ClientScript.GetPostBackEventReference(this, "overrideCheckout") + "}";

	public CheckOutOverrideAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CheckOutOverride"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_00e4: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		if (!(eventArgument == "overrideCheckout"))
		{
			return;
		}
		try
		{
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			if (ConsoleContext.OwnerConflictExists)
			{
				ULS.SendTraceTag(930035825u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current checkout not overridden due to version conflict: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleNode consoleNode = new ConsoleNode();
				ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
				consoleNode2.Action = new ExitWithoutSavingAction();
				consoleNode2.Action.ID = "overrideCheckoutErrorActionExitNoSave";
				consoleNode.ChildConsoleNodes.Add(consoleNode2);
				ShowError((Exception)new SPException(), new ConsoleError(Resources.GetString("ErrorFileVersionConflictOverrideCheckout"), consoleNode));
			}
			else
			{
				SPFile contextualFile = ConsoleUtilities.ContextualFile;
				contextualFile.UndoCheckOut();
				contextualFile.CheckOut();
				ULS.SendTraceTag(929459310u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Successful override of checkout on current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459311u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to override page checkout: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode3 = new ConsoleNode();
			ConsoleNode consoleNode4 = new ConsoleNode(consoleNode3);
			consoleNode4.Action = new ExitWithoutSavingAction();
			consoleNode4.Action.ID = "checkOutOverrideErrorActionExitNoSave";
			consoleNode3.ChildConsoleNodes.Add(consoleNode4);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode3));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
