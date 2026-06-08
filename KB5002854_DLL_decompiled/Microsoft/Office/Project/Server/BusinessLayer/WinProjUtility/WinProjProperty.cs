using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjProperty : Property
{
	public object DefaultValue;

	internal WinProjProperty(PropertyType propertyType, int winprojPid, string databasePropertyIdentifier, string databaseColumnName, int size, VarEnum varEnum, string tableName, Classification classification, bool isFixedLength, bool mayDefer)
		: base(propertyType, winprojPid, databasePropertyIdentifier, databaseColumnName, size, varEnum, tableName, classification, isFixedLength, mayDefer)
	{
	}

	internal WinProjProperty(PropertyType propertyType, int winprojPid, string databasePropertyIdentifier, string databaseColumnName, int size, VarEnum varEnum, string tableName, Classification classification, bool isFixedLength, bool mayDefer, object defaultValue)
		: base(propertyType, winprojPid, databasePropertyIdentifier, databaseColumnName, size, varEnum, tableName, classification, isFixedLength, mayDefer)
	{
		DefaultValue = defaultValue;
	}
}
