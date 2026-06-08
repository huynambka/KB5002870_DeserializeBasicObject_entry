using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileChangeDataContainer
{
	private UserProfileChangeData[] m_Changes;

	private string m_ChangeToken;

	private bool m_HasExceededCountLimit;

	public UserProfileChangeData[] Changes
	{
		get
		{
			return m_Changes;
		}
		set
		{
			m_Changes = value;
		}
	}

	public string ChangeToken
	{
		get
		{
			return m_ChangeToken;
		}
		set
		{
			m_ChangeToken = value;
		}
	}

	public bool HasExceededCountLimit
	{
		get
		{
			return m_HasExceededCountLimit;
		}
		set
		{
			m_HasExceededCountLimit = value;
		}
	}

	public UserProfileChangeDataContainer()
	{
	}

	internal UserProfileChangeDataContainer(List<UserProfileChangeData> changeData, UserProfileChangeToken changeToken, bool hasExceededCountLimit)
	{
		Changes = changeData.ToArray();
		ChangeToken = changeToken.ToString();
		HasExceededCountLimit = hasExceededCountLimit;
	}
}
