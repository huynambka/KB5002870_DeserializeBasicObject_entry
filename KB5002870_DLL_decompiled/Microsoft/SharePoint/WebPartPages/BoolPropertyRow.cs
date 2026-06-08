using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class BoolPropertyRow : PropertySheetRow
{
	private SPEditorPartBoolProperty m_SPEditorPartBoolProperty;

	private CheckBox valueEdit;

	public BoolPropertyRow(SPEditorPartBoolProperty psp)
		: base(psp)
	{
		m_SPEditorPartBoolProperty = psp;
		labelOnRight = true;
	}

	protected override WebControl CreateEditor()
	{
		valueEdit = new CheckBox();
		return valueEdit;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		return new SPEditorPartBoolPropertyApplyChangesEventArgs(valueEdit.Checked);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		valueEdit.Checked = (bool)SPEditorPartPropertySyncChangesEventArgs.Value;
	}
}
