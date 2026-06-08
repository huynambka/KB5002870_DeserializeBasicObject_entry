using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.76.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_76_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WINPROJ_READ_CUSTOM_FIELD_VALUES_FOR_PROJECT sproc";
}
