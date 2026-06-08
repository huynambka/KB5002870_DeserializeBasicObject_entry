namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcFinderColumnEditor : FilterPropertyEditorControl<BusinessDataFilterWebPart>
{
	public BdcFinderColumnEditor(SlicerEntityEditor entityEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)6109), (ComposedPropertyEditor<BusinessDataFilterWebPart>)new BdcFinderSelectEditor("FinderName", "BdtpFinderDropDown", entityEditor, required: true, excludeComplexFields: true))
	{
		base.DisableWhenConnected = true;
	}
}
