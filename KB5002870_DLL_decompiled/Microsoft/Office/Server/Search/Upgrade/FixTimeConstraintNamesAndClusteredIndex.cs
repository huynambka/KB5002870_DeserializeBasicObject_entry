using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class FixTimeConstraintNamesAndClusteredIndex : SearchGathererDatabaseAction
{
	public override string Description => "Fix Clustered index and renames system names to default names.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474250u, string.Format(CultureInfo.InvariantCulture, "Fix Clustered index and renames system names to default names on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.FixTimeConstraintNamesAndClusteredIndex);
	}
}
