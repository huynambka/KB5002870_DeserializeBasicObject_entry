using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.100.0")]
internal class UpdatePeopleQueryRules : SearchAdminDatabaseAction
{
	public override string Description => "Delete the now-defunct query rules from database and modify the regex used for phonenumber";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455710u, string.Format(CultureInfo.InvariantCulture, "UpdatePeopleQueryRules in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleQueryRules());
	}
}
