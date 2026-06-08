using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ExportExplicitTranslationAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonExportExplicitTranslateTranslation
	{
		[DataMember]
		internal string url;
	}

	public override string NavigateUrl => "javascript:Pub.Ribbon.PubCommands.translationModalDialog('export', false, false);";

	internal ExportExplicitTranslationAction()
		: base(checkTranslationEnabled: true)
	{
	}

	internal ExportExplicitTranslationAction(bool checkTranslationEnabled)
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
		JsonExportExplicitTranslateTranslation jsonExportExplicitTranslateTranslation = new JsonExportExplicitTranslateTranslation();
		jsonExportExplicitTranslateTranslation.url = NavigateUrl;
		jsonExportExplicitTranslateTranslation.OutputJson(Page, "exportExplicitTranslation");
	}
}
