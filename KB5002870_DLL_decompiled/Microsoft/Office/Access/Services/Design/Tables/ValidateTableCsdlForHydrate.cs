using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class ValidateTableCsdlForHydrate : ValidateAccessCsdl
{
	public override bool IsValidColumn(Column column, SecureSqlCommand command, out TableException exception)
	{
		return column.ValidateAccessProperties(command, out exception, validateUnenforcedLookups: false);
	}
}
