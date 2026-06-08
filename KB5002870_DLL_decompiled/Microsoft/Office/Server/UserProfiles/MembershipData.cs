using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MembershipData
{
	private MembershipSource m_msSource;

	private string m_strDisplayName;

	private string m_strMailNickname;

	private string m_strUrl;

	private string m_strGroup;

	private MemberGroupData m_MemberGroup;

	private Privacy m_Privacy = Privacy.NotSet;

	private long m_MemberGroupID;

	private long m_ID;

	public MembershipSource Source
	{
		get
		{
			return m_msSource;
		}
		set
		{
			m_msSource = value;
		}
	}

	public MemberGroupData MemberGroup
	{
		get
		{
			return m_MemberGroup;
		}
		set
		{
			m_MemberGroup = value;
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

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public Privacy Privacy
	{
		get
		{
			return m_Privacy;
		}
		set
		{
			m_Privacy = value;
		}
	}

	public string MailNickname
	{
		get
		{
			return m_strMailNickname;
		}
		set
		{
			m_strMailNickname = value;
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

	public long MemberGroupID
	{
		get
		{
			return m_MemberGroupID;
		}
		set
		{
			m_MemberGroupID = value;
		}
	}
}
