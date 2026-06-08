using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class IsVendorTranslationEnabledCustomAction : TranslationConsoleAction
{
	[DataContract]
	internal class JsonIsVendorTranslationEnabled
	{
		[DataMember]
		internal bool enabled;
	}

	internal bool IsVendorTranslationEnabled { get; private set; }

	internal IsVendorTranslationEnabledCustomAction()
		: base(checkTranslationEnabled: false)
	{
		IsVendorTranslationEnabled = TranslationConsoleAction.ValidTranslationState(isMachineTranslation: false);
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return IsVendorTranslationEnabled;
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[2] { "Ribbon.VariationsTabGroup.VariationsDoclibTab", "Ribbon.VariationsListTabGroup.VariationsListTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		if (IsVendorTranslationEnabled)
		{
			JsonIsVendorTranslationEnabled jsonIsVendorTranslationEnabled = new JsonIsVendorTranslationEnabled();
			jsonIsVendorTranslationEnabled.enabled = IsVendorTranslationEnabled;
			jsonIsVendorTranslationEnabled.OutputJson(Page, "isVendorTranslationEnabled");
		}
	}
}
