using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CancelSchedulingAction : ConsoleAction
{
	private const string CancelSchedulingPostBackEventArgument = "cancelSchedulingRequest";

	public override AuthoringStates RequiredStates => AuthoringStates.InEditModeFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.InSharedView | AuthoringStates.IsScheduledStatusTrue | AuthoringStates.MinorVersionsEnabledTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "cancelSchedulingRequest");

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_00a2: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (!(eventArgument == "cancelSchedulingRequest"))
		{
			return;
		}
		try
		{
			if ((int)ConsoleUtilities.ContextualListItem.ModerationInformation.Status == 4)
			{
				ConsoleUtilities.ContextualFile.UnPublish(string.Empty);
				ULS.SendTraceTag(929459568u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Canceled scheduling current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			else
			{
				ULS.SendTraceTag(929459569u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Skipped cancelling since page was not in scheduling state for current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.PathAndQuery, encodeUrl: false);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459570u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to cancel scheduling request for page: {0}. Error: {1}", CommonUtilities.CurrentUri.AbsoluteUri, ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "declinePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
