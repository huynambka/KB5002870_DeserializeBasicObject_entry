using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal abstract class TwoAliasParameterRestriction : AliasedParameterRestriction
{
	protected string m_alias2;

	public string Alias2 => m_alias2;

	public TwoAliasParameterRestriction(string alias, string alias2, string column)
		: base(alias, column)
	{
		m_alias2 = alias2;
	}

	public override string GetParameter(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		return string.Format(CultureInfo.InvariantCulture, "@{0} {2}, @{1} {2}", new object[3]
		{
			base.Alias,
			Alias2,
			column.GetTypeAsString()
		});
	}

	public override string GetWhere(Table table)
	{
		throw new NotImplementedException();
	}
}
