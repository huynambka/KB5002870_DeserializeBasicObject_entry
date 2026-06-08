using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileChangeData
{
	private long m_Id;

	private string m_UserAccountName;

	private string m_UserRemotePersonalSiteHostUrl;

	private Guid m_PolicyId;

	private string m_PropertyName;

	private ChangeTypes m_ChangeType;

	private ObjectTypes m_ObjectType;

	private DateTime m_EventTime;

	private object m_Value;

	public long Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string UserAccountName
	{
		get
		{
			return m_UserAccountName;
		}
		set
		{
			m_UserAccountName = value;
		}
	}

	public string UserRemotePersonalSiteHostUrl
	{
		get
		{
			return m_UserRemotePersonalSiteHostUrl;
		}
		set
		{
			m_UserRemotePersonalSiteHostUrl = value;
		}
	}

	public ChangeTypes ChangeType
	{
		get
		{
			return m_ChangeType;
		}
		set
		{
			m_ChangeType = value;
		}
	}

	public ObjectTypes ObjectType
	{
		get
		{
			return m_ObjectType;
		}
		set
		{
			m_ObjectType = value;
		}
	}

	public DateTime EventTime
	{
		get
		{
			return m_EventTime;
		}
		set
		{
			m_EventTime = value;
		}
	}

	public object Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	public Guid PolicyId
	{
		get
		{
			return m_PolicyId;
		}
		set
		{
			m_PolicyId = value;
		}
	}

	public string PropertyName
	{
		get
		{
			return m_PropertyName;
		}
		set
		{
			m_PropertyName = value;
		}
	}
}
