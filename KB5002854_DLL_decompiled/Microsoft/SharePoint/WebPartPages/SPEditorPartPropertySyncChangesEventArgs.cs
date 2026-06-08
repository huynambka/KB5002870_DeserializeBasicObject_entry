namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SPEditorPartPropertySyncChangesEventArgs
{
	private bool m_enabled;

	public bool Enabled
	{
		get
		{
			return m_enabled;
		}
		set
		{
			m_enabled = value;
		}
	}

	public abstract object Value { get; set; }

	internal SPEditorPartPropertySyncChangesEventArgs()
	{
	}
}
