using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.65.0")]
internal class UpgradeForTaxonomyDictionarySize : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade for taxonomy dictionary size";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455649u, string.Format(CultureInfo.InvariantCulture, "Upgrade for taxonomy dictionary size in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeForTaxonomyDictionarySize);
	}
}
