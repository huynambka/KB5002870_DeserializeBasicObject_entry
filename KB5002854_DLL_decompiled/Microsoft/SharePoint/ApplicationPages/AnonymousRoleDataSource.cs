using System.Data;

namespace Microsoft.SharePoint.ApplicationPages;

public class AnonymousRoleDataSource
{
	private UserRoles m_anonyRolePage;

	public AnonymousRoleDataSource(UserRoles anonyRolePage)
	{
		m_anonyRolePage = anonyRolePage;
	}

	public DataView ListAnonymousUser(string sortExpression)
	{
		m_anonyRolePage.sortExpression = sortExpression;
		return m_anonyRolePage.ListAnonymousUser(sortExpression);
	}
}
