using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class AliasedParameterRestriction : Restriction
{
	protected string m_alias;

	public string Alias => m_alias;

	public AliasedParameterRestriction(string alias, string column)
		: base(column)
	{
		m_alias = alias;
	}

	public override string GetParameter(Table table)
	{
		return string.Format(CultureInfo.InvariantCulture, "@{0} {1}", new object[2]
		{
			Alias,
			table.LookupLogicalColumns(base.ParamName).GetTypeAsString()
		});
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column.Nullable)
		{
			return string.Format(CultureInfo.InvariantCulture, "((@{1} IS NULL AND {0} IS NULL) OR @{1}={0})", new object[2] { column.Name, Alias });
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} = @{1}", new object[2] { column.Name, Alias });
	}
}
