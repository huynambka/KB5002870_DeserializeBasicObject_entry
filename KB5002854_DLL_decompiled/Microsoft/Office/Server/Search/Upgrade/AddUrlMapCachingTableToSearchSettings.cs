using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.34.0")]
internal class AddUrlMapCachingTableToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Add Url Map Caching Table and sprocs";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(9028546u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddUrlMapCachingTableSql);
	}
}
