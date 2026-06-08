using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuickLinkData
{
	private long m_ID;

	private string m_strName;

	private string m_strUrl;

	private string m_strGroup;

	private Privacy m_pPrivacy = Privacy.NotSet;

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
		}
	}

	public string Group
	{
		get
		{
			return m_strGroup;
		}
		set
		{
			m_strGroup = value;
		}
	}

	public Privacy Privacy
	{
		get
		{
			return m_pPrivacy;
		}
		set
		{
			m_pPrivacy = value;
		}
	}

	public string Url
	{
		get
		{
			return m_strUrl;
		}
		set
		{
			m_strUrl = value;
		}
	}

	public long ID
	{
		get
		{
			return m_ID;
		}
		set
		{
			m_ID = value;
		}
	}
}
