using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ImportTranslationAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonImportTranslation
	{
		[DataMember]
		internal string url;
	}

	public override string NavigateUrl => "javascript:Pub.Ribbon.PubCommands.translationModalDialog('import', false, false);";

	internal ImportTranslationAction()
		: base(checkTranslationEnabled: true)
	{
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return TranslationCurrentlyEnabled(currentState, isMachineTranslation: false);
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[5] { "Ribbon.WikiPageTab", "Ribbon.Library", "Ribbon.Document", "Ribbon.ListItem", "Ribbon.List" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonImportTranslation jsonImportTranslation = new JsonImportTranslation();
		jsonImportTranslation.url = NavigateUrl;
		jsonImportTranslation.OutputJson(Page, "importTranslation");
	}
}
