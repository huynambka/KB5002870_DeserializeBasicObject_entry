using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ConstantNotEqRestriction : Restriction
{
	private string m_constant;

	public string Constant => m_constant;

	public ConstantNotEqRestriction(string column, string constant)
		: base(column)
	{
		m_constant = constant;
	}

	public override string GetParameter(Table table)
	{
		return null;
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null || column.Nullable)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.ParamName);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0} <> {1}", new object[2] { column.Name, Constant });
	}
}
