using System;

namespace Microsoft.Office.Project.Server.Data;

internal class SqlDatabaseRole
{
	public static readonly SqlDatabaseRole DatabaseOwner = new SqlDatabaseRole("db_owner");

	private string m_DatabaseRoleName;

	protected SqlDatabaseRole(string roleName)
	{
		if (string.IsNullOrWhiteSpace(roleName))
		{
			throw new ArgumentException("Cannot create a role instance with no name", "roleName");
		}
		m_DatabaseRoleName = roleName;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SqlDatabaseRole sqlDatabaseRole))
		{
			return m_DatabaseRoleName.Equals(obj);
		}
		return m_DatabaseRoleName.Equals(sqlDatabaseRole.m_DatabaseRoleName);
	}

	public override int GetHashCode()
	{
		return m_DatabaseRoleName.GetHashCode();
	}

	public static implicit operator string(SqlDatabaseRole role)
	{
		return role.m_DatabaseRoleName;
	}

	public override string ToString()
	{
		return m_DatabaseRoleName;
	}
}
