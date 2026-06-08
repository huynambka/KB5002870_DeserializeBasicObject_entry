using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SparseColumnSet : Column
{
	public SparseColumnSet(string name)
		: base(name, SqlDbType.Xml, nullable: true)
	{
	}

	internal override string ToStringWithNoNullNoDefault()
	{
		return base.ToStringWithNoNullNoDefault() + " COLUMN_SET FOR ALL_SPARSE_COLUMNS";
	}

	public override string ToString()
	{
		return ToStringWithNoNullNoDefault();
	}
}
