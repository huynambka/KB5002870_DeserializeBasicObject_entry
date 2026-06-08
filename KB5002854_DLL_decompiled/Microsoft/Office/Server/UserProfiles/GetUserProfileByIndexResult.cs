using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GetUserProfileByIndexResult
{
	private PropertyData[] m_objProfile;

	private ContactData[] m_objColleagues;

	private QuickLinkData[] m_objLinks;

	private MembershipData[] m_objMemberships;

	private PinnedLinkData[] m_objPinnedLinks;

	private string m_strNext;

	public string NextValue
	{
		get
		{
			return m_strNext;
		}
		set
		{
			m_strNext = value;
		}
	}

	public PropertyData[] UserProfile
	{
		get
		{
			return m_objProfile;
		}
		set
		{
			m_objProfile = value;
		}
	}

	public ContactData[] Colleagues
	{
		get
		{
			return m_objColleagues;
		}
		set
		{
			m_objColleagues = value;
		}
	}

	public QuickLinkData[] QuickLinks
	{
		get
		{
			return m_objLinks;
		}
		set
		{
			m_objLinks = value;
		}
	}

	public PinnedLinkData[] PinnedLinks
	{
		get
		{
			return m_objPinnedLinks;
		}
		set
		{
			m_objPinnedLinks = value;
		}
	}

	public MembershipData[] Memberships
	{
		get
		{
			return m_objMemberships;
		}
		set
		{
			m_objMemberships = value;
		}
	}
}
