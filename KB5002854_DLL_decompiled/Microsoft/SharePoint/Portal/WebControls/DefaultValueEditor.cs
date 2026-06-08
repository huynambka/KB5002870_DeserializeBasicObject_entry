using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class DefaultValueEditor : FilterPropertyEditorControl<UserInputFilterWebPart>
{
	public DefaultValueEditor()
		: base(LocStringId.Filters_DefaultValueLabel, (ComposedPropertyEditor<UserInputFilterWebPart>)new TextPropertyEditor<UserInputFilterWebPart>("DefaultValue", "GEN_default"))
	{
	}
}
