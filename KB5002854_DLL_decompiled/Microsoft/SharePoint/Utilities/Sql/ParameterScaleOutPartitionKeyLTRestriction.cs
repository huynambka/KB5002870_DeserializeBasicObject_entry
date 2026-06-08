using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterScaleOutPartitionKeyLTRestriction : AliasedParameterRestriction
{
	public ParameterScaleOutPartitionKeyLTRestriction(string column)
		: base("ScaleOutPartitionKeyLT" + column, column)
	{
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} < ISNULL(@{1}, CAST(REPLICATE(0xFF, {2}) AS varbinary({2})))", new object[3] { column.Name, base.Alias, 901 });
	}
}
