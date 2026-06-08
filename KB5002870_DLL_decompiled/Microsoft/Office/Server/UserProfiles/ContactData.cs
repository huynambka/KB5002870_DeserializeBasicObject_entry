using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContactData
{
	private string m_strAccountName;

	private string m_strName;

	private string m_strTitle;

	private string m_strUrl;

	private string m_strEmail;

	private string m_strGroup;

	private bool m_isInWorkGroup;

	private Guid m_UserProfileID;

	private long m_ID;

	private Privacy m_pPrivacy = Privacy.NotSet;

	public string AccountName
	{
		get
		{
			return m_strAccountName;
		}
		set
		{
			m_strAccountName = value;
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

	public bool IsInWorkGroup
	{
		get
		{
			return m_isInWorkGroup;
		}
		set
		{
			m_isInWorkGroup = value;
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

	public string Email
	{
		get
		{
			return m_strEmail;
		}
		set
		{
			m_strEmail = value;
		}
	}

	public string Title
	{
		get
		{
			return m_strTitle;
		}
		set
		{
			m_strTitle = value;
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

	public Guid UserProfileID
	{
		get
		{
			return m_UserProfileID;
		}
		set
		{
			m_UserProfileID = value;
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
