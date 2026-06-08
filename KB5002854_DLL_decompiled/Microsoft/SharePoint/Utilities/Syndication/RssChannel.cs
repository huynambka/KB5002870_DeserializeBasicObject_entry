using System;
using System.Collections;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssChannel
{
	private string m_Title = string.Empty;

	private Uri m_Link = RssDefault.Uri;

	private string m_Description = string.Empty;

	private string m_Copyright = string.Empty;

	private string m_ManagingEditor = string.Empty;

	private string m_WebMaster = string.Empty;

	private DateTime m_LastBuildDate = DateTime.MinValue;

	private string m_Generator = string.Empty;

	private Uri m_Docs = RssDefault.Uri;

	private int m_TimeToLive = -1;

	private RssImage m_Image;

	private ArrayList m_Items = new ArrayList();

	private bool m_TreatAsList;

	private string m_Language = string.Empty;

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

	public string Copyright
	{
		get
		{
			return m_Copyright;
		}
		set
		{
			m_Copyright = value;
		}
	}

	public string ManagingEditor
	{
		get
		{
			return m_ManagingEditor;
		}
		set
		{
			m_ManagingEditor = value;
		}
	}

	public string WebMaster
	{
		get
		{
			return m_WebMaster;
		}
		set
		{
			m_WebMaster = value;
		}
	}

	public DateTime LastBuildDate
	{
		get
		{
			return m_LastBuildDate;
		}
		set
		{
			m_LastBuildDate = value;
		}
	}

	public string Generator
	{
		get
		{
			return m_Generator;
		}
		set
		{
			m_Generator = value;
		}
	}

	public Uri Docs
	{
		get
		{
			return m_Docs;
		}
		set
		{
			m_Docs = value;
		}
	}

	public int TimeToLive
	{
		get
		{
			return m_TimeToLive;
		}
		set
		{
			m_TimeToLive = value;
		}
	}

	public string Language
	{
		get
		{
			return m_Language;
		}
		set
		{
			m_Language = value;
		}
	}

	public RssImage Image
	{
		get
		{
			return m_Image;
		}
		set
		{
			m_Image = value;
		}
	}

	public ArrayList Items => m_Items;

	public bool TreatAsList
	{
		get
		{
			return m_TreatAsList;
		}
		set
		{
			m_TreatAsList = value;
		}
	}

	public void AddItem(RssItem item)
	{
		Items.Add(item);
	}
}
