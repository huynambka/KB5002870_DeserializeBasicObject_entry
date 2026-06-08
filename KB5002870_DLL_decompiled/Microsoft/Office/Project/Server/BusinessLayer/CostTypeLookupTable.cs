using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CostTypeLookupTable : LookupTableDefinition
{
	public CostTypeLookupTable(CultureInfo currentCulture)
		: base(currentCulture, LookupTables.COST_TYPE_LT_UID, "CUSTFLD_COSTTYPE_NAME_TXT")
	{
	}
}
