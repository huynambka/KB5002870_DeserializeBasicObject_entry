using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RBSLookupTable : LookupTableDefinition
{
	public RBSLookupTable(CultureInfo currentCulture)
		: base(currentCulture, LookupTables.RBS_LT_UID, "CUSTFLD_RBS_NAME_TXT")
	{
	}
}
