using System;

namespace Microsoft.Office.Project.Server.Data;

internal sealed class SqlCollation
{
	public static readonly SqlCollation Latin1_General_CI_AS_KS_WS = new SqlCollation("Latin1_General_CI_AS_KS_WS");

	private string m_Collation;

	public SqlCollation(string collation)
	{
		foreach (char c in collation)
		{
			if (('a' > c || 'z' < c) && ('A' > c || 'Z' < c) && ('0' > c || '9' < c) && '_' != c)
			{
				throw new ArgumentOutOfRangeException("collation");
			}
		}
		m_Collation = collation;
	}

	public override string ToString()
	{
		return m_Collation;
	}
}
