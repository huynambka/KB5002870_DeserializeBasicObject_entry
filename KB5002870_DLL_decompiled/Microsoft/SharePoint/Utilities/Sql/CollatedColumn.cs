using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class CollatedColumn : Column
{
	private string m_coll;

	public CollatedColumn(string name, SqlDbType type, int size, string collation, bool nullable)
		: base(name, type, size, nullable, null)
	{
		m_coll = collation;
	}

	internal override string ToStringWithNoNullNoDefault()
	{
		return base.ToStringWithNoNullNoDefault() + " COLLATE " + m_coll;
	}
}
