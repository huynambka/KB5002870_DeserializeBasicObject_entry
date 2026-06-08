using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterStrictlyBetweenRestriction : TwoAliasParameterRestriction
{
	public ParameterStrictlyBetweenRestriction(string column)
		: base("GT" + column, "LT" + column, column)
	{
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "((@{1} IS NULL OR {0} > @{1}) AND (@{2} IS NULL OR {0} < @{2}))", new object[3] { column.Name, base.Alias, base.Alias2 });
	}
}
