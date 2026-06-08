using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.144.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_144_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_ENTITY_LINKS_ReadLinkCountsForEntities to return link counts per entity per link type";
}
