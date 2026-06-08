using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MachineTranslateTranslationAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonMachineTranslateTranslation
	{
		[DataMember]
		internal string url;
	}

	public override string NavigateUrl => "javascript:Pub.Ribbon.PubCommands.translationModalDialog('export', true, false);";

	internal MachineTranslateTranslationAction()
		: base(checkTranslationEnabled: true)
	{
	}

	internal MachineTranslateTranslationAction(bool checkTranslationEnabled)
		: base(checkTranslationEnabled)
	{
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return TranslationCurrentlyEnabled(currentState, isMachineTranslation: true);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[5] { "Ribbon.PublishTab", "Ribbon.Library", "Ribbon.Document", "Ribbon.ListItem", "Ribbon.List" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonMachineTranslateTranslation jsonMachineTranslateTranslation = new JsonMachineTranslateTranslation();
		jsonMachineTranslateTranslation.url = NavigateUrl;
		jsonMachineTranslateTranslation.OutputJson(Page, "machineTranslateTranslation");
	}
}
