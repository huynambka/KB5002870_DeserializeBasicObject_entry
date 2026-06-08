using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.198.0")]
internal class DeletePeopleNameTransformAndActionFromPeopleSource : SearchAdminDatabaseAction
{
	public override string Description => "Delete the People Name Query Transform and Action from People Source";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457682u, string.Format(CultureInfo.InvariantCulture, "Delete the People Name Query Transform and Action from People Source in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleNameQueryRuleInPeopleSource());
	}
}
