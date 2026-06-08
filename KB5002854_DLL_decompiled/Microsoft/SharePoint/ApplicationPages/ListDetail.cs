namespace Microsoft.SharePoint.ApplicationPages;

public class ListDetail
{
	private string m_Url;

	private string m_Title;

	private string m_Description;

	public string Url => m_Url;

	public string Title => m_Title;

	public string Description => m_Description;

	internal ListDetail(string url, string title, string description)
	{
		m_Url = url;
		m_Title = title;
		m_Description = description;
	}
}
