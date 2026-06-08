using System.Data;

namespace Microsoft.SharePoint.ApplicationPages;

public class SharingLinksRolesDataSource
{
	private UserRoles m_sharingLinksRolePage;

	public SharingLinksRolesDataSource(UserRoles SharingLinksRolePage)
	{
		m_sharingLinksRolePage = SharingLinksRolePage;
	}

	public DataTable ListSharingLinksGroupUsers()
	{
		return m_sharingLinksRolePage.ListSharingLinksGroupUsers();
	}
}
