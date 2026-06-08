using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RssEnclosure
{
	private string m_Url = "";

	private int m_Length = -1;

	private string m_Type = "";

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

	public int Length
	{
		get
		{
			return m_Length;
		}
		set
		{
			m_Length = value;
		}
	}

	public string Type
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}
}
