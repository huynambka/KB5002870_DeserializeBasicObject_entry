using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.78.0")]
internal class AddSearchTaxonomyTableToSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add SearchTaxonomyTerms table to Search Settings DB";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22893699u, string.Format(CultureInfo.InvariantCulture, "Add SearchTaxonomyTerms table on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddSearchTaxonomyTableSql);
	}
}
