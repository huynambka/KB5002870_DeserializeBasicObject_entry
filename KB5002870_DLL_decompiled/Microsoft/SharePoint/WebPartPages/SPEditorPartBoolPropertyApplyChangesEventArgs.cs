namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartBoolPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private bool m_value;

	public override object Value => m_value;

	public bool BooleanValue => m_value;

	internal SPEditorPartBoolPropertyApplyChangesEventArgs(bool value)
	{
		m_value = value;
	}
}
