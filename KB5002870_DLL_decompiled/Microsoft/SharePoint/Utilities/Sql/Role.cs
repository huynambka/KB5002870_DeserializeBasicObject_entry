using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class Role
{
	private string m_roleName;

	private StringBuilder m_rolePermission;

	public string Name => m_roleName;

	public StringBuilder Permission
	{
		get
		{
			return m_rolePermission;
		}
		set
		{
			m_rolePermission = value;
		}
	}

	public Role(string role, StringBuilder rolePermission)
	{
		m_roleName = role;
		m_rolePermission = rolePermission;
	}

	public bool AddPermission(StringBuilder newPermission)
	{
		if (Permission != null && newPermission != null && newPermission.Length != 0)
		{
			Permission.Append(newPermission.ToString());
			return true;
		}
		return false;
	}

	public bool AddPermission(string newPermission)
	{
		if (Permission != null && newPermission != null && newPermission.Length != 0)
		{
			Permission.Append(newPermission);
			return true;
		}
		return false;
	}

	public bool GenerateSql(TextWriter tw)
	{
		if (Permission != null)
		{
			tw.WriteLine(Permission);
			tw.WriteLine("GO");
			return true;
		}
		return false;
	}
}
