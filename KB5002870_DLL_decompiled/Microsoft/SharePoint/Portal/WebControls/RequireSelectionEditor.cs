using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class RequireSelectionEditor : FilterPropertyEditorControl<UserInputFilterWebPart>
{
	public RequireSelectionEditor()
		: base((ComposedPropertyEditor<UserInputFilterWebPart>)new BooleanPropertyEditor<UserInputFilterWebPart>(LocStringId.Filters_RequireSelectionLabel, "RequireSelection", "GEN_required"))
	{
	}
}
