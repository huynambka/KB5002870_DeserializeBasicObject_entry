using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterLEQRestriction : AliasedParameterRestriction
{
	public ParameterLEQRestriction(string column)
		: base("LEQ" + column, column)
	{
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} <= @{1}", new object[2] { column.Name, base.Alias });
	}
}
