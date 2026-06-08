using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class PublishingPageCheckoutHandler : CheckoutCommandHandler, IPostBackEventHandler
{
	public override string HandlerCommand => ((SPRibbonCommandHandler)this).DefaultPostbackHandlerCommand;

	public PublishingPageCheckoutHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_00f7: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		if (!(eventArgument == ((SPRibbonCommandHandler)this).ClientSideCommandId))
		{
			return;
		}
		SPListItem listItem = SPContext.Current.ListItem;
		try
		{
			if (listItem == null || listItem.File == null)
			{
				return;
			}
			if (!ConsoleUtilities.IsCheckedOutToCurrentUser() && !ConsoleUtilities.IsCheckedOutByOtherUser())
			{
				listItem.File.CheckOut();
				if (!((SPRibbonCommandHandler)this).parentStateControl.EnsureItemSavedIfEditMode(false))
				{
					listItem.File.UndoCheckOut();
					return;
				}
				ULS.SendTraceTag(1714973555u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Checked out current page: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
				((SPRibbonCommandHandler)this).parentStateControl.OnPageStateChanged();
				string contextUri = ((SPRibbonCommandHandler)this).parentStateControl.ContextUri;
				if ((int)ConsoleUtilities.GetContextualControlMode(((Control)(object)this).Page) == 2)
				{
					SPUtility.Redirect(ConsoleUtilities.DesignModeUrl(contextUri), (SPRedirectFlags)96, HttpContext.Current);
				}
				else
				{
					ConsoleUtilities.CleanRedirect(contextUri, encodeUrl: false, endResponse: true);
				}
			}
			else
			{
				((SPRibbonCommandHandler)this).SetGenericBlockingMessage(SPResource.GetString(CultureInfo.CurrentCulture, "PageStatePageCheckedOutBySomebodyElse", new object[0]));
			}
		}
		catch (SPException ex)
		{
			SPException genericErrorMessage = ex;
			((SPRibbonCommandHandler)this).SetGenericErrorMessage((Exception)(object)genericErrorMessage);
		}
	}
}
