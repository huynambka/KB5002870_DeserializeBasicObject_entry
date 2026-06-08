namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartCharPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private char m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			CharValue = (char)value;
		}
	}

	public char CharValue
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	internal SPEditorPartCharPropertySyncChangesEventArgs()
	{
	}
}
