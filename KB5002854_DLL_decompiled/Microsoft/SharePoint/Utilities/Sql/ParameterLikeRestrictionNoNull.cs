using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ParameterLikeRestrictionNoNull : ParameterLikeRestriction
{
	public ParameterLikeRestrictionNoNull(string column)
		: base(column)
	{
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} LIKE @{1}", new object[2] { column.Name, base.Alias });
	}
}
