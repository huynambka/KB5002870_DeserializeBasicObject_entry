using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class AllowMultipleSelectionsEditor : FilterPropertyEditorControl<MultiValuedUserInputFilterWebPart>
{
	public AllowMultipleSelectionsEditor()
		: base((ComposedPropertyEditor<MultiValuedUserInputFilterWebPart>)new BooleanPropertyEditor<MultiValuedUserInputFilterWebPart>(LocStringId.Filters_AllowMultipleSelectionsLabel, "AllowMultipleSelections", "GEN_allowMultiple"))
	{
		base.AffectsCompatibilityWithNonAdvancedConsumers = true;
		base.DisableWhenConnected = true;
	}
}
