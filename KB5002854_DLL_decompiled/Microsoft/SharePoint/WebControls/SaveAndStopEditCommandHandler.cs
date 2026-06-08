using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SaveAndStopEditCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupSaveAndStop";

	public string ForceSaveCommand => Page.ClientScript.GetPostBackEventReference(this, "forceSave");

	public override string HandlerCommand
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
			stringBuilder.Append(base.DefaultPostbackHandlerCommand);
			return stringBuilder.ToString();
		}
	}

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isSaveAndStopEditEnabled();";

	public SaveAndStopEditCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (parentStateControl.EnsureItemSavedIfEditMode(eventArgument))
		{
			PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
		}
	}
}
