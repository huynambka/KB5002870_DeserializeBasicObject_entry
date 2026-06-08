using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ComputedColumn : Column
{
	public string Formula { get; set; }

	public ComputedColumn(string name, string expression)
		: base(name, SqlDbType.Udt, 0, nullable: false, null)
	{
		Formula = expression;
	}

	public override string ToString()
	{
		return "[" + base.Name + "] AS " + Formula;
	}
}
