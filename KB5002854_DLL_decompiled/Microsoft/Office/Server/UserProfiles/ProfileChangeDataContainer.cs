using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileChangeDataContainer
{
	private long m_lastId;

	private string m_lastChangeToken;

	private ProfileChangeData[] m_profileChangeData;

	public ProfileChangeData[] ProfileChangeData
	{
		get
		{
			return m_profileChangeData;
		}
		set
		{
			m_profileChangeData = value;
		}
	}

	public long LastId
	{
		get
		{
			return m_lastId;
		}
		set
		{
			m_lastId = value;
		}
	}

	public string LastChangeToken
	{
		get
		{
			return m_lastChangeToken;
		}
		set
		{
			m_lastChangeToken = value;
		}
	}
}
