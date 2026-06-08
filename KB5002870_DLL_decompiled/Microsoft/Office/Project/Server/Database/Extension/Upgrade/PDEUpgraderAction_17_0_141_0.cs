using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.141.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_141_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update dynamic category permission evaluation sproc MSP_WEB_FN_SEC_ResourcesInCategoryRule3 to grant same permissions to project owner for resources on approved engagements as it grants for resources on that project's team";
}
