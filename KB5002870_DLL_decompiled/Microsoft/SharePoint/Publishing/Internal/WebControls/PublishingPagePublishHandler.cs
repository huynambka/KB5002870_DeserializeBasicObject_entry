using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPagePublishHandler : PublishCommandHandler
{
	public override string HandlerCommand => ((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand;

	public PublishingPagePublishHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_0139: Expected O, but got Unknown
		try
		{
			if (!(eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId))
			{
				return;
			}
			PublishingPage currentPage = PublishingPage.GetPublishingPage(SPContext.Current.ListItem);
			PublishingPageStateControl publishingPageStateControl = ((SPRibbonCommandHandler)this).parentStateControl as PublishingPageStateControl;
			bool wasRouted = false;
			if (!publishingPageStateControl.SaveAndRouteIfNecessary(eventArgument, ref currentPage, saveOnly: false, out wasRouted))
			{
				return;
			}
			publishingPageStateControl.CheckinPage(currentPage);
			Guid defaultContentApprovalWorkflowId = ConsoleUtilities.ContextualListItem.ParentList.DefaultContentApprovalWorkflowId;
			if (defaultContentApprovalWorkflowId != Guid.Empty)
			{
				PublishAction.LaunchDefaultApprovalWorkflow(currentPage.ListItem, defaultContentApprovalWorkflowId, currentPage.Uri.ToString());
				return;
			}
			SPFile file = currentPage.ListItem.File;
			string text = publishingPageStateControl.GetCheckinComments();
			if (string.IsNullOrEmpty(text))
			{
				text = file.CheckInComment;
			}
			if (ConsoleUtilities.ContextualList.EnableMinorVersions)
			{
				file.Publish(text);
				ULS.SendTraceTag(942961766u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Published current page: {0}", file.ServerRelativeUrl);
			}
			if (ConsoleUtilities.ContextualList.EnableModeration)
			{
				file.Approve(text);
				ULS.SendTraceTag(942961767u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Approved current page: {0}", file.ServerRelativeUrl);
			}
			ConsoleUtilities.CleanRedirect(PublishingPageStateControl.GetRedirectUrlForCurrentPage(currentPage, wasRouted), encodeUrl: true, endResponse: true);
		}
		catch (SPException ex)
		{
			SPException genericErrorMessage = ex;
			((SPRibbonCommandHandler)this).SetGenericErrorMessage((Exception)(object)genericErrorMessage);
		}
	}
}
