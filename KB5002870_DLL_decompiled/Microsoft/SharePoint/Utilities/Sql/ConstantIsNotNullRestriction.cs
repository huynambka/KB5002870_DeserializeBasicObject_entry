using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ConstantIsNotNullRestriction : Restriction
{
	public ConstantIsNotNullRestriction(string column)
		: base(column)
	{
	}

	public override string GetParameter(Table table)
	{
		return null;
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null || !column.Nullable)
		{
			throw new InvalidOperationException(table.Name + base.ParamName);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} IS NOT NULL", new object[1] { column.Name });
	}
}
