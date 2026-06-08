namespace Microsoft.SharePoint.ApplicationPages;

public class SiteDetail
{
	private string m_Url;

	private string m_Title;

	private string m_Description;

	private string m_OwnerLoginName;

	private string m_OwnerEmail;

	private string m_ContentDatabaseName;

	public string Url => m_Url;

	public string Title => m_Title;

	public string Description => m_Description;

	public string OwnerLoginName => m_OwnerLoginName;

	public string OwnerEmail => m_OwnerEmail;

	public string ContentDatabaseName => m_ContentDatabaseName;

	internal SiteDetail(string url, string title, string description, string ownerLoginName, string ownerEmail, string contentDatabaseName)
	{
		m_Url = url;
		m_Title = title;
		m_Description = description;
		m_OwnerLoginName = ownerLoginName;
		m_OwnerEmail = ownerEmail;
		m_ContentDatabaseName = contentDatabaseName;
	}
}
