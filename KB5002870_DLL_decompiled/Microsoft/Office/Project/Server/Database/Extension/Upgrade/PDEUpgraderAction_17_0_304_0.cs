using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.304.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_304_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix internal filtering issue with sproc MSP_Create_MSP_EpmFlagLookupTable_OlapView_OlapdatabaseUid";
}
