using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectStateLookupTable : LookupTableDefinition
{
	public ProjectStateLookupTable(CultureInfo currentCulture)
		: base(currentCulture, LookupTables.PROJECT_STATE_LT_UID, "CUSTFLD_STATE_NAME_TXT", new LookupTableItem(LookupTables.PROJECT_STATE_PROPOSED_LT_STRUCT_UID, "PROJECT_PROPOSAL_STATE_PROPOSED"), new LookupTableItem(LookupTables.PROJECT_STATE_APPROVED_LT_STRUCT_UID, "PROJECT_PROPOSAL_STATE_APPROVED"), new LookupTableItem(LookupTables.PROJECT_STATE_REJECTED_LT_STRUCT_UID, "PROJECT_PROPOSAL_STATE_REJECTED"))
	{
	}
}
