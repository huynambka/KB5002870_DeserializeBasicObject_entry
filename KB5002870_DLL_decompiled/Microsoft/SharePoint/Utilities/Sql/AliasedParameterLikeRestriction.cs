using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class AliasedParameterLikeRestriction : AliasedParameterRestriction
{
	public AliasedParameterLikeRestriction(string alias, string column)
		: base(alias, column)
	{
	}

	public override string GetParameter(Table table)
	{
		return string.Format(CultureInfo.InvariantCulture, "@{0} {1}", new object[2] { base.Alias, "nvarchar(1024)" });
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null || column.Nullable)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.Alias);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} LIKE @{1}", new object[2] { column.Name, base.Alias });
	}
}
