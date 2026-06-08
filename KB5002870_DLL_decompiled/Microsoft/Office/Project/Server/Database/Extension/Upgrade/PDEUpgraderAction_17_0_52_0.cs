using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.52.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_52_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs MSP_CustomField_Read_ByResourceUIDList and MSP_Outline_ReadLookupTables_ByResourceUIDList";
}
