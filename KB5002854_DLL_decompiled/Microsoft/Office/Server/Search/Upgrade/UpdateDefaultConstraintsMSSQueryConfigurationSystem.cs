using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.116.0")]
internal class UpdateDefaultConstraintsMSSQueryConfigurationSystem : SearchAdminDatabaseAction
{
	public override string Description => "Adds default constraints to MSSQueryConfigurationSystem and remove StackedRelevantResults from Actions";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455754u, string.Format(CultureInfo.InvariantCulture, "Add default constraints to MSSQueryConfigurationSystem in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateDefaultConstraintsMSSQueryConfigurationSystem);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.RemoveStackedRelevantResultsFromActions);
	}
}
