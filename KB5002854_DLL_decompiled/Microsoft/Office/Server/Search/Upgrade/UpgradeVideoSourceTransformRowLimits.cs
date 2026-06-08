using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.149.0")]
internal class UpgradeVideoSourceTransformRowLimits : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB video query transform with latest row limits due to video vertical necessitated changes";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457605u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoQueryTransformProperties);
	}
}
