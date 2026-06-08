using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class CheckBoundedRangeConstraint : CheckConstraint
{
	private string m_lowerBound;

	private string m_upperBound;

	public string LowerBound => m_lowerBound;

	public string UpperBound => m_upperBound;

	public override string Condition => "[" + base.Column.Name + "]>=(" + LowerBound + ") AND [" + base.Column.Name + "]<=(" + UpperBound + ")";

	public CheckBoundedRangeConstraint(string name, Table tbl, string col, string lowerBound, string upperBound)
		: base(name, tbl, col)
	{
		m_lowerBound = lowerBound;
		m_upperBound = upperBound;
	}
}
