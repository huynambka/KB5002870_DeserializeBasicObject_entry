using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal abstract class CheckConstraint
{
	private string m_name;

	private Table m_tbl;

	private Column m_col;

	public string Name => m_name;

	public Table Table => m_tbl;

	public Column Column => m_col;

	public abstract string Condition { get; }

	public CheckConstraint(string name, Table tbl, string col)
	{
		m_name = name;
		m_tbl = tbl;
		m_col = tbl.LookupLogicalColumns(col);
	}
}
