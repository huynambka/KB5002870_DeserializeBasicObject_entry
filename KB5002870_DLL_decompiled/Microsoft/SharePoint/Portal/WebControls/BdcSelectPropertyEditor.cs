using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class BdcSelectPropertyEditor : StringSelectPropertyEditor<BusinessDataFilterWebPart>
{
	private SlicerEntityEditor entityEditor;

	protected SlicerEntityEditor EntityEditor => entityEditor;

	protected BdcSelectPropertyEditor(string controlId, SlicerEntityEditor entityEditor, bool required)
		: base(controlId, required)
	{
		this.entityEditor = entityEditor;
		SlicerEntityEditor slicerEntityEditor = this.entityEditor;
		EventHandler value = delegate
		{
			Repopulate();
		};
		slicerEntityEditor.EntityChanged += value;
	}
}
