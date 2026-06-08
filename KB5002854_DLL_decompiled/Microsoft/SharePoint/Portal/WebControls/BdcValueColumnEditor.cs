namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcValueColumnEditor : FilterPropertyEditorControl<BusinessDataFilterWebPart>
{
	public BdcValueColumnEditor(SlicerEntityEditor entityEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2193), (ComposedPropertyEditor<BusinessDataFilterWebPart>)new BdcFieldSelectEditor("ValueFieldName", "BDC_value", entityEditor, required: true, excludeComplexFields: true))
	{
		base.DisableWhenConnected = true;
	}
}
