using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class HealthLookupTable : LookupTableDefinition
{
	public HealthLookupTable(CultureInfo currentCulture)
		: base(currentCulture, LookupTables.TASK_HEALTH_LT_UID, "CUSTFLD_HEALTH_NAME_TXT", new LookupTableItem(LookupTables.TASK_HEALTH_BLANK_LT_STRUCT_UID, "TASK_HEALTH_BLANK_VALUE_TXT"), new LookupTableItem(LookupTables.TASK_HEALTH_ON_SCHEDULE_LT_STRUCT_UID, "TASK_HEALTH_ON_SCHEDULE_VALUE_TXT"), new LookupTableItem(LookupTables.TASK_HEALTH_LATE_LT_STRUCT_UID, "TASK_HEALTH_LATE_VALUE_TXT"), new LookupTableItem(LookupTables.TASK_HEALTH_EARLY_LT_STRUCT_UID, "TASK_HEALTH_EARLY_VALUE_TXT"), new LookupTableItem(LookupTables.TASK_HEALTH_BLOCKED_LT_STRUCT_UID, "TASK_HEALTH_BLOCKED_VALUE_TXT"), new LookupTableItem(LookupTables.TASK_HEALTH_COMPLETED_LT_STRUCT_UID, "TASK_HEALTH_COMPLETED_VALUE_TXT"))
	{
	}
}
