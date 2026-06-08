using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.200.0")]
internal class UpdateResultSourceDescriptions : SearchAdminDatabaseAction
{
	public override string Description => "Update result source descriptions";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457684u, string.Format(CultureInfo.InvariantCulture, "Update result source descriptions in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateResultSourceDescriptions());
	}
}
