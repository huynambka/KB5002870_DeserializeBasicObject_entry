namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SPEditorPartProperty
{
	public delegate void SyncChangesHandler(SPEditorPartProperty property, SPEditorPartPropertySyncChangesEventArgs syncChangesEventArgs);

	public delegate bool ApplyChangesHandler(SPEditorPartProperty property, SPEditorPartPropertyApplyChangesEventArgs eventArgs);

	private string m_name;

	private string m_displayName;

	private string m_description;

	private string m_categoryName;

	private bool m_requiresDesignerPermission;

	public string Name => m_name;

	public string DisplayName => m_displayName;

	public string Category
	{
		get
		{
			return m_categoryName;
		}
		set
		{
			m_categoryName = value;
		}
	}

	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	public bool RequiresDesignerPermission
	{
		get
		{
			return m_requiresDesignerPermission;
		}
		set
		{
			m_requiresDesignerPermission = value;
		}
	}

	public event SyncChangesHandler SyncChanges;

	public event ApplyChangesHandler ApplyChanges;

	internal SPEditorPartProperty(string name, string displayName, bool requiresDesignerPermission)
	{
		m_name = name;
		m_displayName = displayName;
		m_requiresDesignerPermission = requiresDesignerPermission;
	}

	internal void OnSyncChanges(SPEditorPartPropertySyncChangesEventArgs syncData)
	{
		if (this.SyncChanges != null)
		{
			this.SyncChanges(this, syncData);
		}
		else
		{
			syncData.Enabled = false;
		}
	}

	internal void OnApplyChanges(SPEditorPartPropertyApplyChangesEventArgs applyEventArgs)
	{
		if (this.ApplyChanges != null)
		{
			this.ApplyChanges(this, applyEventArgs);
		}
	}

	internal abstract SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs();
}
