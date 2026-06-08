using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectDepartmentsLookupTable : LookupTableDefinition
{
	public ProjectDepartmentsLookupTable(CultureInfo currentCulture)
		: base(currentCulture, LookupTables.DEPARTMENTS_LT_UID, "DEPARTMENT_NAME_TXT")
	{
	}
}
