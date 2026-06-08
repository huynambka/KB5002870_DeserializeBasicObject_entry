using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageOverrideCheckoutHandler : OverrideCheckoutCommandHandler, IPostBackEventHandler
{
	public override string HandlerCommand => ((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand;

	public PublishingPageOverrideCheckoutHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_00bc: Expected O, but got Unknown
		if (!(eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId))
		{
			return;
		}
		try
		{
			if (!ConsoleContext.VersionConflictExists)
			{
				SPFile contextualFile = ConsoleUtilities.ContextualFile;
				contextualFile.UndoCheckOut();
				contextualFile.CheckOut();
				ULS.SendTraceTag(1714973556u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Successful override of checkout on current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				((SPRibbonCommandHandler)this).parentStateControl.OnPageStateChanged();
				ConsoleUtilities.CleanRedirect(CommonUtilities.CurrentUri.AbsoluteUri, encodeUrl: false, endResponse: true);
			}
			else
			{
				ULS.SendTraceTag(1714973557u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Console: Current checkout not overridden due to version conflict: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				((SPRibbonCommandHandler)this).SetGenericErrorMessage(SPResource.GetString(CultureInfo.CurrentCulture, "PageStatePageOverrideCheckoutVersionConflict", new object[0]));
			}
		}
		catch (SPException ex)
		{
			SPException genericErrorMessage = ex;
			((SPRibbonCommandHandler)this).SetGenericErrorMessage((Exception)(object)genericErrorMessage);
		}
	}
}
