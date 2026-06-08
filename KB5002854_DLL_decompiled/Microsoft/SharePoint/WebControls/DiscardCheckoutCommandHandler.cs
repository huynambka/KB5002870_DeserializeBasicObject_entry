using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DiscardCheckoutCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "PageStateGroupDiscardCheckout";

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

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isDiscardCheckoutEnabled();";

	public DiscardCheckoutCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == ClientSideCommandId)
		{
			try
			{
				SPPageStateContext.ContextualFile.UndoCheckOut();
				ULS.SendTraceTag(909402981u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Checkout discarded for current page: {0}", parentStateControl.ContextUri);
				PageStateUtilities.CleanRedirect(parentStateControl.ContextUri, encodeUrl: false, endResponse: true);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(909402993u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to discard page ({0}) checkout: {1}", parentStateControl.ContextUri, ex.Message);
				SetGenericErrorMessage(ex);
			}
		}
	}
}
