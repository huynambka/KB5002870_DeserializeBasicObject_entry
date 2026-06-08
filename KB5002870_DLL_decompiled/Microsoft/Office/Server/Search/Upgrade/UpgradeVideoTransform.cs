using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.12.0")]
internal class UpgradeVideoTransform : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB video query transform to correct version, which includes search terms, path, and tag info.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4543951u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoQueryTransformTemplateToLatest);
	}
}
