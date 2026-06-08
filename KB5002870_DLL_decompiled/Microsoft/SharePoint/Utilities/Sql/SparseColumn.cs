using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SparseColumn : Column
{
	public SparseColumn(string name, SqlDbType type)
		: base(name, type, nullable: true)
	{
	}

	public SparseColumn(string name, SqlDbType type, int size)
		: base(name, type, size, nullable: true)
	{
	}

	internal override string ToStringWithNoNullNoDefault()
	{
		return base.ToStringWithNoNullNoDefault() + " SPARSE";
	}
}
