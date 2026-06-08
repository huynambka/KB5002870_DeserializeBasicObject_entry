namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartStringPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private string m_value;

	public override object Value => m_value;

	public string StringValue => m_value;

	internal SPEditorPartStringPropertyApplyChangesEventArgs(string value)
	{
		m_value = value;
	}
}
