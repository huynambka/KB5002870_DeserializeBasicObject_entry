namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ListDescriptionColumnEditor : FilterPropertyEditorControl<SpListFilterWebPart>
{
	public ListDescriptionColumnEditor(ListViewEditor viewEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2180), (ComposedPropertyEditor<SpListFilterWebPart>)new ListFieldSelectEditor("DescriptionFieldGuid", "SP_description", viewEditor, required: false))
	{
	}
}
