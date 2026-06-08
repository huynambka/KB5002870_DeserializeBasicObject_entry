using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class CheckExactValueConstraint : CheckConstraint
{
	private string m_value;

	public string Value => m_value;

	public override string Condition => "[" + base.Column.Name + "] = " + Value;

	public CheckExactValueConstraint(string name, Table tbl, string col, string value)
		: base(name, tbl, col)
	{
		m_value = value;
	}
}
