using System.Data;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserRolesDataSource
{
	private UserRoles m_userRolePage;

	public UserRolesDataSource(UserRoles userRolePage)
	{
		m_userRolePage = userRolePage;
	}

	public DataView ListUsers(string sortExpression)
	{
		if (!string.IsNullOrEmpty(m_userRolePage.sortExpression))
		{
			sortExpression = m_userRolePage.sortExpression;
		}
		return m_userRolePage.ListUsers(sortExpression);
	}
}
