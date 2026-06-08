using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.209.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_209_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding WVIEW_GROUPING_SORTING_PARAMS in VIEWS_REPORTS tables to list of non-PIIed columns in diagviews";
}
