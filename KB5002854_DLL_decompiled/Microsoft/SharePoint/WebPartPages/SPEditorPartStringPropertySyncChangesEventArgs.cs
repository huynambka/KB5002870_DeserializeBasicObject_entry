namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartStringPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
{
	private string m_value;

	public override object Value
	{
		get
		{
			return m_value;
		}
		set
		{
			StringValue = (string)value;
		}
	}

	public string StringValue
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

	internal SPEditorPartStringPropertySyncChangesEventArgs()
	{
	}
}
