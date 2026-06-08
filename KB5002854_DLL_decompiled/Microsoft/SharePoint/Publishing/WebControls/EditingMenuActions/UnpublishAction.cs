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
public sealed class UnpublishAction : ConsoleAction
{
	private const string UnpublishPostBackEventArgument = "unpublishPage";

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.InSharedView | AuthoringStates.IsScheduledStatusTrue | AuthoringStates.MinorVersionsEnabledTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)20;

	public override string NavigateUrl => "javascript:if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UnpublishConfirmation"))) + "')) " + Page.ClientScript.GetPostBackEventReference(this, "unpublishPage");

	public UnpublishAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("UnpublishPage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_005d: Expected O, but got Unknown
		if (!(eventArgument == "unpublishPage"))
		{
			return;
		}
		try
		{
			ConsoleUtilities.ContextualFile.UnPublish(string.Empty);
			ULS.SendTraceTag(929459571u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Unpublished current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459572u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to unpublish page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode actions = new ConsoleNode();
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, actions));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		AuthoringStates currentState2 = ConsoleNode.CurrentState(Page);
		if (ConsoleNode.IsValidStateForNode(AuthoringStates.MinorVersionsEnabledTrue, currentState2) && (ConsoleNode.IsValidStateForNode(AuthoringStates.IsMajorVersionTrue, currentState2) || ConsoleNode.IsValidStateForNode(AuthoringStates.IsScheduledStatusTrue, currentState2)))
		{
			return true;
		}
		return ConsoleNode.IsValidStateForNode(RequiredStates, currentState2);
	}
}
