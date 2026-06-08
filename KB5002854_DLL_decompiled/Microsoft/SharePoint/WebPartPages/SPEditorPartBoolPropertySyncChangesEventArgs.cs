namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartBoolPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private bool m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BooleanValue = (bool)value;
		}
	}

	public bool BooleanValue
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

	internal SPEditorPartBoolPropertySyncChangesEventArgs()
	{
	}
}
