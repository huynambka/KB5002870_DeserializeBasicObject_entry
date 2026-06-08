namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartNumericPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private object m_value;

	public override object Value => m_value;

	internal SPEditorPartNumericPropertyApplyChangesEventArgs(object value)
	{
		m_value = value;
	}
}
