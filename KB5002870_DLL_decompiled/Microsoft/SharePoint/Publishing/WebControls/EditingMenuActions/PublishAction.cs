using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishAction : ConsoleAction
{
	internal const string PublishIcon = "/_layouts/images/cnspub16.gif";

	internal const string SubmitForApprovalIcon = "/_layouts/images/cnssfa16.gif";

	private const string PublishPostBackEventArgument = "publishPage";

	public override AuthoringStates RequiredStates => PublishActionRequiredStates;

	public override SPBasePermissions UserRights => PublishActionUserRights;

	public override string NavigateUrl => "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "publishPage");

	public override string DisplayText => PublishActionDisplayText;

	public override string ImageUrl => PublishActionImageUrl;

	internal static string PublishActionImageUrl
	{
		get
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList != null && contextualList.EnableModeration)
			{
				return "/_layouts/images/cnssfa16.gif";
			}
			return "/_layouts/images/cnspub16.gif";
		}
	}

	internal static AuthoringStates PublishActionRequiredStates => AuthoringStates.PageIsExpiredFalse | AuthoringStates.IsDocLibListItemTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.InSharedView | AuthoringStates.IsMajorVersionFalse | AuthoringStates.IsScheduledStatusFalse | AuthoringStates.IsPendingApprovalFalse | AuthoringStates.IsApprovalWorkflowRunningFalse | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.MinorVersionsEnabledTrue;

	internal static SPBasePermissions PublishActionUserRights => (SPBasePermissions)4;

	internal static string PublishActionDisplayText
	{
		get
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList != null && contextualList.EnableModeration)
			{
				return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePublishContentApprovalEnabled"));
			}
			return string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ConsolePublishContentApprovalDisabled"));
		}
	}

	public PublishAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("PublishPage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0103: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if (!(eventArgument == "publishPage"))
		{
			return;
		}
		try
		{
			CmsSecurityUtilities.EnsureEvaluationNotExpired();
			if (!EnsureItemSavedIfEditMode(forceSave: false) || !ConsoleUtilities.GetIsSchedulingInformationValid())
			{
				return;
			}
			if ((int)ConsoleUtilities.ContextualFile.CheckOutType != 2)
			{
				if (!EnsureAllRequiredFieldsPopulated())
				{
					return;
				}
				ConsoleUtilities.ContextualFile.CheckIn(string.Empty);
				ULS.SendTraceTag(929459509u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Checked in current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			Guid defaultContentApprovalWorkflowId = ConsoleUtilities.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				LaunchDefaultApprovalWorkflow(ConsoleUtilities.ContextualListItem, defaultContentApprovalWorkflowId, null);
				return;
			}
			if (ConsoleUtilities.ContextualList.EnableMinorVersions)
			{
				ConsoleUtilities.ContextualFile.Publish(string.Empty);
				ULS.SendTraceTag(929459510u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Published/Submitted current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			CleanRedirect(null);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459511u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to publish page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "publishPageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	internal static void LaunchDefaultApprovalWorkflow(SPListItem item, Guid approvalWorkflowId, string sourceParam)
	{
		SPList parentList = item.ParentList;
		if (parentList.WorkflowAssociations.UpdateAssociationsToLatestVersion())
		{
			SPWeb val = parentList.ParentWeb.Site.OpenWeb(parentList.ParentWeb.ID);
			try
			{
				SPList list = val.GetList(parentList.RootFolder.ServerRelativeUrl);
				approvalWorkflowId = list.DefaultContentApprovalWorkflowId;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		string url = (string.IsNullOrEmpty(sourceParam) ? CommonUtilities.CurrentUri.PathAndQuery : sourceParam);
		ConsoleUtilities.CleanRedirect(SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowInitiation) + "?List=" + SPHttpUtility.UrlKeyValueEncode(item.ParentList.ID.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)item).ID.ToString(CultureInfo.InvariantCulture)) + "&TemplateId=" + SPHttpUtility.UrlKeyValueEncode(approvalWorkflowId.ToString()) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.RemoveAuthoringErrors(ConsoleUtilities.CleanDisplayModeUrl(url))), encodeUrl: true, endResponse: true);
	}

	private static void CleanRedirect(string sourceParam)
	{
		string url = (string.IsNullOrEmpty(sourceParam) ? CommonUtilities.CurrentUri.PathAndQuery : sourceParam);
		ConsoleUtilities.CleanRedirect(url, encodeUrl: false);
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return PublishActionIsCurrentlyEnabled(Page);
	}

	internal static bool PublishActionIsCurrentlyEnabled(Page page)
	{
		AuthoringStates currentState = ConsoleNode.CurrentState(page);
		if ((ConsoleNode.IsValidStateForNode(AuthoringStates.InEditModeTrue | AuthoringStates.IsCheckedOutToOtherUserFalse, currentState) || ConsoleNode.IsValidStateForNode(AuthoringStates.IsCheckedOutToCurrentUserTrue, currentState)) && ConsoleNode.IsValidStateForNode(AuthoringStates.InSharedView | AuthoringStates.SaveConflictExistsFalse | AuthoringStates.MinorVersionsEnabledTrue, currentState))
		{
			return true;
		}
		return ConsoleNode.IsValidStateForNode(PublishActionRequiredStates, currentState);
	}
}
