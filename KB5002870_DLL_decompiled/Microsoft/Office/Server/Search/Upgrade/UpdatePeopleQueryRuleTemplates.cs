using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.70.0")]
internal class UpdatePeopleQueryRuleTemplates : SearchAdminDatabaseAction
{
	public override string Description => "Update Templates for People Query Rules";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455681u, string.Format(CultureInfo.InvariantCulture, "Update Templates for People Name Rules in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleQueryTemplate);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleResultTitleUrlTemplate);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleQueryProperties);
	}
}
