using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterGTRestriction : AliasedParameterRestriction
{
	public ParameterGTRestriction(string column)
		: base("GT" + column, column)
	{
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} > @{1}", new object[2] { column.Name, base.Alias });
	}
}
