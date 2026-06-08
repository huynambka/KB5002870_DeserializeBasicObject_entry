using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ShowEmptyEditor : FilterPropertyEditorControl<MultiValuedUserInputFilterWebPart>
{
	public ShowEmptyEditor()
		: base((ComposedPropertyEditor<MultiValuedUserInputFilterWebPart>)new BooleanPropertyEditor<MultiValuedUserInputFilterWebPart>(LocStringId.Filters_ShowEmptyValueLabel, "ShowEmptyValue", "GEN_showEmpty"))
	{
	}
}
