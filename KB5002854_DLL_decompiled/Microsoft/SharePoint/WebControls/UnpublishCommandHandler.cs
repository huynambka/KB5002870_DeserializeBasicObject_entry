using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UnpublishCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupUnpublish";

	protected override string WaitForCallbackStringId => "PageStateWaitScreenUnpublishing";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isUnpublishEnabled();";

	public UnpublishCommandHandler(SPPageStateControl psc)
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
			SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
			if (contextualListItem != null && contextualListItem.File != null)
			{
				contextualListItem.File.UnPublish(string.Empty);
				ULS.SendTraceTag(909403512u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "unpublished page : {0}", parentStateControl.ContextUri);
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(909403513u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to unpublish page ({0}) : {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
		RefreshPageState();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationFileUnpublished"));
	}
}
