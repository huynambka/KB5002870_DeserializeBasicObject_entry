using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class CheckSetConstraint : CheckConstraint
{
	private string m_validExpsCsv;

	public string ValidExpressionsCsv => m_validExpsCsv;

	public override string Condition => "[" + base.Column.Name + "] NOT IN (" + ValidExpressionsCsv + ")";

	public CheckSetConstraint(Table tbl, string col, string[] validValues)
		: base("", tbl, col)
	{
		m_validExpsCsv = SqlSchema.ArrayToDelimitedString(validValues, ",");
	}
}
