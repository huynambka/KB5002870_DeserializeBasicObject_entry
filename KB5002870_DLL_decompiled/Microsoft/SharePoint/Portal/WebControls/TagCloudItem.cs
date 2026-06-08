using System;

namespace Microsoft.SharePoint.Portal.WebControls;

public class TagCloudItem
{
	private string m_Name;

	private long m_Count;

	private string m_Link;

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public long Count
	{
		get
		{
			return m_Count;
		}
		set
		{
			m_Count = value;
		}
	}

	public string Link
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

	public TagCloudItem(string name, long count, string link)
	{
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		Name = name;
		Count = count;
		Link = link;
	}
}
