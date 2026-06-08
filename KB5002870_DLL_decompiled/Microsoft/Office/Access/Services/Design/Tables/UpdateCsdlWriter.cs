using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class UpdateCsdlWriter : CsdlWriter
{
	public override string GetColumnId(Column column)
	{
		return column.ID;
	}

	public override string GetDefaultConstraintId(DefaultConstraint defaultConstraint)
	{
		return defaultConstraint.ID;
	}
}
