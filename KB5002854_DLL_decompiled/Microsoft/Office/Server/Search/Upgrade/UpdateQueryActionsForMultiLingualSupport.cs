using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.54.0")]
internal class UpdateQueryActionsForMultiLingualSupport : SearchAdminDatabaseAction
{
	public override string Description => "Update Query Actions table for supporting the multilingual string";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455637u, string.Format(CultureInfo.InvariantCulture, "Update Query Actions table for supporting the multilingual string in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateQueryActionsForMultiLingualSupport);
	}
}
