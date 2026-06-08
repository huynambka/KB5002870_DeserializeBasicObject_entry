namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class BdcPickerTypeEditor : FilterPropertyEditorControl<BusinessDataFilterWebPart>
{
	private sealed class InternalEditor : BdcSelectPropertyEditor
	{
		private const int MaxItems = 200;

		public InternalEditor(SlicerEntityEditor entityEditor)
			: base("BDC_pickerType", entityEditor, required: false)
		{
		}

		protected override void ApplyChanges(BusinessDataFilterWebPart webPart)
		{
		}

		protected override void SyncChanges(BusinessDataFilterWebPart webPart)
		{
			base.ListWithItems.SelectedIndex = 0;
		}

		protected override void AddListItems()
		{
			base.List.Items.Add(StringResourceManager.GetString((LocStringId)2190));
		}
	}

	public BdcPickerTypeEditor(SlicerEntityEditor entityEditor)
		: base(WCUtil.Text(htmlEncode: false, (LocStringId)2188), (ComposedPropertyEditor<BusinessDataFilterWebPart>)new InternalEditor(entityEditor))
	{
	}
}
