namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcDescriptionColumnEditor : FilterPropertyEditorControl<BusinessDataFilterWebPart>
{
	public BdcDescriptionColumnEditor(SlicerEntityEditor entityEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2192), (ComposedPropertyEditor<BusinessDataFilterWebPart>)new BdcFieldSelectEditor("DescriptionFieldName", "BDC_description", entityEditor, required: false, excludeComplexFields: false))
	{
	}
}
