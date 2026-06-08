using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class ValidateLinkedTableCsdl : IValidateCsdl
{
	public bool IsValidPropertyList(IEnumerable<XElement> properties)
	{
		return true;
	}

	public bool IsValidColumn(Column column, SecureSqlCommand command, out TableException exception)
	{
		exception = null;
		return true;
	}

	public bool IsValidPrimaryKeyElementList(IEnumerable<XElement> elements)
	{
		return true;
	}

	public bool IsValidKey(Table table, Key key)
	{
		return true;
	}

	public bool IsValidDataMacroList(IEnumerable<XElement> dataMacros)
	{
		return true;
	}
}
