using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageSaveAndStopEditHandler : SaveAndStopEditCommandHandler
{
	public override string HandlerCommand => PublishingPageStateControl.PrependNotificationCode(((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand, "SP.Publishing.Resources.notificationMessageSaving");

	public PublishingPageSaveAndStopEditHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_004b: Expected O, but got Unknown
		try
		{
			if (eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId)
			{
				PublishingPage currentPage = PublishingPage.GetPublishingPage(SPContext.Current.ListItem);
				PublishingPageStateControl publishingPageStateControl = ((SPRibbonCommandHandler)this).parentStateControl as PublishingPageStateControl;
				bool wasRouted = false;
				if (publishingPageStateControl.SaveAndRouteIfNecessary(eventArgument, ref currentPage, saveOnly: true, out wasRouted))
				{
					ConsoleUtilities.CleanRedirect(PublishingPageStateControl.GetRedirectUrlForCurrentPage(currentPage, wasRouted), encodeUrl: true, endResponse: true);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1579210u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to checkin page ({0}) : {1}", ((SPRibbonCommandHandler)this).parentStateControl.ContextUri, ((Exception)(object)ex2).Message);
			((SPRibbonCommandHandler)this).SetGenericErrorMessage((Exception)(object)ex2);
		}
	}
}
