using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.39.0")]
internal class AddCustomClaimsMappingTableToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Add CustomClaimsMapping table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(17311452u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddCustomClaimsMappingTable);
	}
}
