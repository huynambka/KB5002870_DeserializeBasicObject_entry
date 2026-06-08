using System;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssImage
{
	private string m_Title = string.Empty;

	private string m_Url = string.Empty;

	private Uri m_Link = RssDefault.Uri;

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public string Url
	{
		get
		{
			return m_Url;
		}
		set
		{
			m_Url = value;
		}
	}

	public Uri Link
	{
		get
		{
			return m_Link;
		}
		set
		{
			m_Link = value;
		}
	}
}
