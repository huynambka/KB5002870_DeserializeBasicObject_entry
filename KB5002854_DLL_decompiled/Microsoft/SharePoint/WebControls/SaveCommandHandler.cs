using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SaveCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupSave";

	public override string HandlerCommand => base.DefaultPostbackHandlerCommand;

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isSaveEnabled();";

	public SaveCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == ClientSideCommandId && parentStateControl.EnsureItemSavedIfEditMode(forceSave: false))
		{
			string url = PageStateUtilities.AddQueryStringParameterToUrl(parentStateControl.ContextUri, "ControlMode", "Edit");
			url = PageStateUtilities.AddQueryStringParameterToUrl(url, "DisplayMode", "Design");
			SPRedirectFlags sPRedirectFlags = SPRedirectFlags.DoNotEncodeUrl;
			SPUtility.Redirect(url, sPRedirectFlags, HttpContext.Current);
		}
	}
}
