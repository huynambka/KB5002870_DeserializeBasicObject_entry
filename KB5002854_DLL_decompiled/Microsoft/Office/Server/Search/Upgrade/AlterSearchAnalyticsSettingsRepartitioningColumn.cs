using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.183.0")]
internal class AlterSearchAnalyticsSettingsRepartitioningColumn : SearchAdminDatabaseAction
{
	public override string Description => "Alter search analytics settings column 'partitioning' from bit to tinyint";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457667u, string.Format(CultureInfo.InvariantCulture, "Alter search analytics settings column 'partitioning' from bit to tinyint '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AlterSearchAnalyticsSettingsRepartitioningColumn);
	}
}
