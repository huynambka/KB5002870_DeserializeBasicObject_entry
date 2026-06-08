using System;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssGuid
{
	private string m_Name = string.Empty;

	private bool m_IsPermaLink = true;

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

	public bool IsPermaLink
	{
		get
		{
			return m_IsPermaLink;
		}
		set
		{
			m_IsPermaLink = value;
		}
	}
}
