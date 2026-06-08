namespace Microsoft.Office.Project.Server.Data;

internal sealed class SqlServerRole
{
	public static readonly SqlServerRole SecurityAdministrator = new SqlServerRole("securityadmin");

	public static readonly SqlServerRole DatabaseCreator = new SqlServerRole("dbcreator");

	private string m_Role;

	private SqlServerRole(string role)
	{
		m_Role = role;
	}

	public override string ToString()
	{
		return m_Role;
	}
}
