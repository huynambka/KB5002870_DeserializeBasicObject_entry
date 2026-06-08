using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InCommonData
{
	private ContactData m_cdManager;

	private ContactData[] m_cdColleagues;

	private MembershipData[] m_mdMemberships;

	public ContactData Manager
	{
		get
		{
			return m_cdManager;
		}
		set
		{
			m_cdManager = value;
		}
	}

	public ContactData[] Colleagues
	{
		get
		{
			return m_cdColleagues;
		}
		set
		{
			m_cdColleagues = value;
		}
	}

	public MembershipData[] Memberships
	{
		get
		{
			return m_mdMemberships;
		}
		set
		{
			m_mdMemberships = value;
		}
	}
}
