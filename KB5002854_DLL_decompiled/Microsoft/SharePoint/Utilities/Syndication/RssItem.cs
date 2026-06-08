using System;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssItem
{
	private string m_Title = string.Empty;

	private Uri m_Link = RssDefault.Uri;

	private string m_Description = string.Empty;

	private string m_Author = string.Empty;

	private DateTime m_PubDate = DateTime.Now;

	private string m_Category = string.Empty;

	private RssEnclosure m_Enclosure;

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

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			m_Description = value;
		}
	}

	public string Author
	{
		get
		{
			return m_Author;
		}
		set
		{
			m_Author = value;
		}
	}

	public RssEnclosure Enclosure
	{
		get
		{
			return m_Enclosure;
		}
		set
		{
			m_Enclosure = value;
		}
	}

	public DateTime PubDate
	{
		get
		{
			return m_PubDate;
		}
		set
		{
			m_PubDate = value;
		}
	}

	public string Category
	{
		get
		{
			return m_Category;
		}
		set
		{
			m_Category = value;
		}
	}
}
