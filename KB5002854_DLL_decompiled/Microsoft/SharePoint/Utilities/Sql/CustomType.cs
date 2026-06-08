using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class CustomType
{
	private SqlDbType m_type;

	private string m_name;

	private int m_size;

	public string Name => m_name;

	public SqlDbType Type => m_type;

	public int Size => m_size;

	public CustomType(string name, SqlDbType type, int size)
	{
		m_type = type;
		m_size = size;
		m_name = name;
		SqlSchema.ValidateSqlDbType(type, m_size);
	}
}
