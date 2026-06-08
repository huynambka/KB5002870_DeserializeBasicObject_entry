using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.38.0")]
internal class AddAnalysisEngineConfiguration : SearchAdminDatabaseAction
{
	public override string Description => "Add MSSSearchAnalysisEngineConfiguration table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455622u, string.Format(CultureInfo.InvariantCulture, "Add MSSSearchAnalysisEngineConfiguration table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddAnalysisEngineConfigurationTable);
	}
}
