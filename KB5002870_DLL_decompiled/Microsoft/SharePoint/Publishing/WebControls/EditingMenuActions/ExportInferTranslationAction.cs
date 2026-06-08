using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ExportInferTranslationAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonExportInferTranslateTranslation
	{
		[DataMember]
		internal string url;
	}

	public override SPBasePermissions UserRights => (SPBasePermissions)260;

	public override string NavigateUrl => "javascript:Pub.Ribbon.PubCommands.translationModalDialog('export', false, true);";

	internal ExportInferTranslationAction()
		: base(checkTranslationEnabled: true)
	{
	}

	internal ExportInferTranslationAction(bool checkTranslationEnabled)
		: base(checkTranslationEnabled)
	{
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return TranslationCurrentlyEnabled(currentState, isMachineTranslation: false);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[5] { "Ribbon.PublishTab", "Ribbon.Library", "Ribbon.Document", "Ribbon.ListItem", "Ribbon.List" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonExportInferTranslateTranslation jsonExportInferTranslateTranslation = new JsonExportInferTranslateTranslation();
		jsonExportInferTranslateTranslation.url = NavigateUrl;
		jsonExportInferTranslateTranslation.OutputJson(Page, "exportInferTranslation");
	}
}
