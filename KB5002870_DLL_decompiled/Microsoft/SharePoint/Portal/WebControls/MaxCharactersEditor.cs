using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class MaxCharactersEditor : FilterPropertyEditorControl<SPSlicerTextWebPart>
{
	public MaxCharactersEditor()
		: base(LocStringId.Filters_MaximumCharactersLabel, (ComposedPropertyEditor<SPSlicerTextWebPart>)new IntPropertyEditor<SPSlicerTextWebPart>("MaximumCharacters", "TXT_maxLen", 0, int.MaxValue, required: false))
	{
	}
}
