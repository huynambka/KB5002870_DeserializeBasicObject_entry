using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.178.0")]
internal class UpdatePeopleQueryTransformProperties2 : SearchAdminDatabaseAction
{
	public override string Description => "Update properties for People Query transforms";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457634u, string.Format(CultureInfo.InvariantCulture, "Update properties for People Query Transforms in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleQueryProperties);
	}
}
