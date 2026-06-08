using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PinnedLinkData
{
	private long m_ID;

	private string m_strName;

	private string m_strUrl;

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
