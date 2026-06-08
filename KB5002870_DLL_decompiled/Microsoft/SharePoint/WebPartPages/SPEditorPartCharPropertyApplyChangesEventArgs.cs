namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartCharPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
{
	private char m_value;

	public override object Value => m_value;

	public char CharValue => m_value;

	internal SPEditorPartCharPropertyApplyChangesEventArgs(char value)
	{
		m_value = value;
	}
}
