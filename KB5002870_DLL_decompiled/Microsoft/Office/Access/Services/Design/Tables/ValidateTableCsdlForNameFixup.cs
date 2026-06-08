using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class ValidateTableCsdlForNameFixup : IValidateCsdl
{
	private const int NumberOfExpectedEventDataMacro = 3;

	public bool IsValidPropertyList(IEnumerable<XElement> properties)
	{
		return (long)properties.Count() <= 255L;
	}

	public bool IsValidColumn(Column column, SecureSqlCommand command, out TableException exception)
	{
		exception = null;
		return true;
	}

	public bool IsValidPrimaryKeyElementList(IEnumerable<XElement> elements)
	{
		return elements.Count() == 1;
	}

	public bool IsValidKey(Table table, Key key)
	{
		return key.IsValidAccessKey(table);
	}

	public bool IsValidDataMacroList(IEnumerable<XElement> dataMacros)
	{
		return dataMacros.Count() == 3;
	}
}
