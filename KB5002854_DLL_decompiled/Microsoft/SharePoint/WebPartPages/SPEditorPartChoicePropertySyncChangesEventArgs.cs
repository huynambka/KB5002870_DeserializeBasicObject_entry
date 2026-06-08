namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartChoicePropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private int m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			SelectedIndex = (int)value;
		}
	}

	public int SelectedIndex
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

	internal SPEditorPartChoicePropertySyncChangesEventArgs()
	{
	}
}
