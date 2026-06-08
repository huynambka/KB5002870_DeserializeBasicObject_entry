namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ListValueColumnEditor : FilterPropertyEditorControl<SpListFilterWebPart>
{
	public ListValueColumnEditor(ListViewEditor viewEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2179), (ComposedPropertyEditor<SpListFilterWebPart>)new ListFieldSelectEditor("ValueFieldGuid", "SP_value", viewEditor, required: true))
	{
		base.DisableWhenConnected = true;
	}
}
