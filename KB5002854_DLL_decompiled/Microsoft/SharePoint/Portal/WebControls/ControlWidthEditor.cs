using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ControlWidthEditor : FilterPropertyEditorControl<UserInputFilterWebPart>
{
	public ControlWidthEditor()
		: base(LocStringId.Filters_ControlWidthLabel, (ComposedPropertyEditor<UserInputFilterWebPart>)new TextPropertyEditor<UserInputFilterWebPart>("FilterMainControlWidthPixels", "GEN_width", 5))
	{
	}
}
