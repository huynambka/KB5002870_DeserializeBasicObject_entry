namespace Microsoft.SharePoint.Utilities;

public class DesignPreviewSaveData
{
	private SPWeb m_web;

	private string m_layoutUrl;

	private bool m_shouldSetMasterUrl;

	private string m_themedCssFolderUrl;

	private bool m_propertiesAppliedToWeb;

	public SPWeb Web => m_web;

	public string LayoutUrl => m_layoutUrl;

	public bool ShouldSetMasterUrl => m_shouldSetMasterUrl;

	public string ThemedCssFolderUrl => m_themedCssFolderUrl;

	public bool PropertiesAppliedToWeb
	{
		get
		{
			return m_propertiesAppliedToWeb;
		}
		set
		{
			m_propertiesAppliedToWeb = value;
		}
	}

	public DesignPreviewSaveData(SPWeb web, string layoutUrl, bool shouldSetMasterUrl, string themedCssFolderUrl)
	{
		m_web = web;
		m_layoutUrl = layoutUrl;
		m_shouldSetMasterUrl = shouldSetMasterUrl;
		m_themedCssFolderUrl = themedCssFolderUrl;
	}
}
