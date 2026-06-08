using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UpdatePageStateCommandHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	public override string ClientSideCommandId => "PageStateUpdatePageState";

	public override string HandlerCommand => base.DefaultCallbackHandlerCommand;

	public override string IsEnabledHandler => "true;";

	public UpdatePageStateCommandHandler(SPPageStateControl psc)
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
		RefreshPageState();
		return BuildReturnValue(null);
	}
}
