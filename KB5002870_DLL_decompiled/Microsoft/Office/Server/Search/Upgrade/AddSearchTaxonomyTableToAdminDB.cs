using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.127.0")]
internal class AddSearchTaxonomyTableToAdminDB : SearchAdminDatabaseAction
{
	public override string Description => "Add SearchTaxonomyTerms table to Search Admin DB";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22893698u, string.Format(CultureInfo.InvariantCulture, "Add SearchTaxonomyTerms table on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddSearchTaxonomyTableSql);
	}
}
