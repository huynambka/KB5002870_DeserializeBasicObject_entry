using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

internal sealed class ModifyWebPartAction : ConsoleAction
{
	private WebPart myWebPart;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl => "javascript:" + ConsoleUtilities.WebPartModeSwitchingJavascript(Page, switchToDesign: true) + "MSOTlPn_ShowToolPane2('Edit','" + SPHttpUtility.EcmaScriptStringLiteralEncode(myWebPart.ID) + "');";

	private ModifyWebPartAction()
	{
		DisplayText = string.Empty;
	}

	public ModifyWebPartAction(WebPart webPart)
	{
		myWebPart = webPart;
		DisplayText = webPart.DisplayTitle;
	}
}
