using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MachineTranslateTranslationInferAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonMachineTranslateTranslationInfer
	{
		[DataMember]
		internal string url;
	}

	public override string NavigateUrl => "javascript:Pub.Ribbon.PubCommands.translationModalDialog('export', true, true);";

	public override SPBasePermissions UserRights => (SPBasePermissions)260;

	internal MachineTranslateTranslationInferAction()
		: base(checkTranslationEnabled: true)
	{
	}

	internal MachineTranslateTranslationInferAction(bool checkTranslationEnabled)
		: base(checkTranslationEnabled)
	{
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return TranslationCurrentlyEnabled(currentState, isMachineTranslation: true);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[4] { "Ribbon.Library", "Ribbon.Document", "Ribbon.ListItem", "Ribbon.List" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonMachineTranslateTranslationInfer jsonMachineTranslateTranslationInfer = new JsonMachineTranslateTranslationInfer();
		jsonMachineTranslateTranslationInfer.url = NavigateUrl;
		jsonMachineTranslateTranslationInfer.OutputJson(Page, "machineTranslateInferTranslation");
	}
}
