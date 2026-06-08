using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CheckoutCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	private const string PostBackArgument = "checkout";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenCheckingOut";

	public override string ClientSideCommandId => "PageStateGroupCheckout";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isCheckoutEnabled();";

	public CheckoutCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string evtHandler)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		SPListItem listItem = SPContext.Current.ListItem;
		try
		{
			if (listItem != null && listItem.File != null)
			{
				if (!SPUtility.IsCheckedOut(listItem))
				{
					listItem.File.CheckOut();
					SPPageStateContext.SetAuthoredItemInformation(Page, parentStateControl.CurrentItemVersion, parentStateControl.CurrentItemCheckoutOwner);
					ULS.SendTraceTag(909402418u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Checked out current page: {0}", parentStateControl.ContextUri);
				}
				else
				{
					SetGenericBlockingMessage(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse"));
				}
			}
		}
		catch (SPException genericErrorMessage)
		{
			SetGenericErrorMessage(genericErrorMessage);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationFileCheckedOut"));
	}
}
