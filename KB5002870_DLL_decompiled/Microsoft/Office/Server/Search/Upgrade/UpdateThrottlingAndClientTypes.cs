using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.67.0")]
internal class UpdateThrottlingAndClientTypes : SearchAdminDatabaseAction
{
	public override string Description => "Update throttling and client types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455650u, string.Format(CultureInfo.InvariantCulture, "Update throttling and client types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateThrottlingAndClientTypes);
	}
}
