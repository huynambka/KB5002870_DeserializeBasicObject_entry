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
public sealed class ApproveOrDeclineAction : ConsoleAction
{
	private const string ApproveOrDeclinePostBackEventArgument = "approveOrDeclinePage";

	public override AuthoringStates RequiredStates => ApproveAction.ApproveActionRequiredStates | AuthoringStates.IsPendingApprovalTrue | AuthoringStates.CheckedOutVersionExistsFalse;

	public override SPBasePermissions UserRights => ApproveAction.NonWorkflowApproveActionUserRights;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "approveOrDeclinePage");

	public ApproveOrDeclineAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ApprovePage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_00ee: Expected O, but got Unknown
		if (!(eventArgument == "approveOrDeclinePage"))
		{
			return;
		}
		try
		{
			SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
			if (EnsureItemSavedIfEditMode(forceSave: false) && ConsoleUtilities.GetIsSchedulingInformationValid())
			{
				string url = SiteAdminUrls.GetUrl(SiteAdminPages.Approve) + "?ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)contextualListItem).ID.ToString(CultureInfo.InvariantCulture)) + "&List=" + ConsoleUtilities.ContextualList.ID.ToString() + "&Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery));
				ULS.SendTraceTag(930036017u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Current page being checked in: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				ConsoleUtilities.CleanRedirect(url);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459565u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to decline page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "approveOrDeclinePageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}
}
