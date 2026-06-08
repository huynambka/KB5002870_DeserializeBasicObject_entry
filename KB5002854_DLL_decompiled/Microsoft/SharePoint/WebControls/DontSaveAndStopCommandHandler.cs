using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DontSaveAndStopCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupDontSaveAndStop";

	public override string HandlerCommand
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (confirm('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateExitNoSaveConfirmation")));
			stringBuilder.Append("')) {");
			stringBuilder.Append(base.DefaultPostbackHandlerCommand);
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isDontSaveAndStopEnabled();";

	public DontSaveAndStopCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == ClientSideCommandId)
		{
			ULS.SendTraceTag(909402417u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Console: Current page exited without saving: {0}", parentStateControl.ContextUri);
			PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
		}
	}
}
