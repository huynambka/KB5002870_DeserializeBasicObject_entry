using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.89.0")]
internal class UpgradeVideoTransformForQueryBuilder : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB video query transform to include the tokens required for use in Query Builder as a pre-defined query";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455699u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoQueryTransformTemplateToLatest);
	}
}
