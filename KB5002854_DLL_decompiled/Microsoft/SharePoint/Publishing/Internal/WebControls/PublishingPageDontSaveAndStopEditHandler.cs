using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageDontSaveAndStopEditHandler : DontSaveAndStopCommandHandler
{
	public override string HandlerCommand => PublishingPageStateControl.PrependNotificationCode(((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand, "SP.Publishing.Resources.notificationMessageReverting");

	public PublishingPageDontSaveAndStopEditHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_002f: Expected O, but got Unknown
		try
		{
			if (eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId)
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(SPContext.Current.ListItem);
				ConsoleUtilities.CleanRedirect(PublishingPageStateControl.GetRedirectUrlForCurrentPage(publishingPage, wasRouted: false), encodeUrl: true, endResponse: true);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(294987u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to checkin page ({0}) : {1}", ((SPRibbonCommandHandler)this).parentStateControl.ContextUri, ((Exception)(object)ex2).Message);
			((SPRibbonCommandHandler)this).SetGenericErrorMessage((Exception)(object)ex2);
		}
	}
}
