using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal interface IValidateCsdl
{
	bool IsValidPropertyList(IEnumerable<XElement> properties);

	bool IsValidColumn(Column column, SecureSqlCommand command, out TableException exception);

	bool IsValidPrimaryKeyElementList(IEnumerable<XElement> elements);

	bool IsValidKey(Table table, Key key);

	bool IsValidDataMacroList(IEnumerable<XElement> dataMacros);
}
