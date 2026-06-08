using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class IsMachineTranslationEnabledCustomAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonIsMachineTranslationEnabled
	{
		[DataMember]
		internal bool enabled;
	}

	internal bool IsMachineTranslationEnabled { get; private set; }

	internal IsMachineTranslationEnabledCustomAction()
		: base(checkTranslationEnabled: false)
	{
		IsMachineTranslationEnabled = TranslationConsoleAction.ValidTranslationState(isMachineTranslation: true);
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return IsMachineTranslationEnabled;
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[2] { "Ribbon.VariationsTabGroup.VariationsDoclibTab", "Ribbon.VariationsListTabGroup.VariationsListTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		if (IsMachineTranslationEnabled)
		{
			JsonIsMachineTranslationEnabled jsonIsMachineTranslationEnabled = new JsonIsMachineTranslationEnabled();
			jsonIsMachineTranslationEnabled.enabled = IsMachineTranslationEnabled;
			jsonIsMachineTranslationEnabled.OutputJson(Page, "isMachineTranslationEnabled");
		}
	}
}
