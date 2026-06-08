using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class AddMSSChangeLogCookiesLogLogTimeIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSChangeLogCookiesLog_LogTime Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSChangeLogCookiesLogLogTimeIndex();
}
