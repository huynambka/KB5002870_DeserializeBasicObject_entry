using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class OverrideCheckoutCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupOverrideCheckout";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isOverrideCheckoutEnabled();";

	public OverrideCheckoutCommandHandler(SPPageStateControl psc)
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
		try
		{
			if (string.Equals(SPPageStateContext.AuthoredItemOwner, parentStateControl.CurrentItemCheckoutOwner, StringComparison.OrdinalIgnoreCase))
			{
				SPFile contextualFile = SPPageStateContext.ContextualFile;
				contextualFile.UndoCheckOut();
				contextualFile.CheckOut();
				ULS.SendTraceTag(909403446u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Console: Successful override of checkout on current page: {0}", parentStateControl.ContextUri);
			}
			else
			{
				ULS.SendTraceTag(909403447u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Console: Current checkout not overridden due to version conflict: {0}", parentStateControl.ContextUri);
				SetGenericErrorMessage(SPResource.GetString("PageStatePageOverrideCheckoutVersionConflict"));
			}
		}
		catch (SPException genericErrorMessage)
		{
			SetGenericErrorMessage(genericErrorMessage);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationOverrideCheckout"));
	}
}
