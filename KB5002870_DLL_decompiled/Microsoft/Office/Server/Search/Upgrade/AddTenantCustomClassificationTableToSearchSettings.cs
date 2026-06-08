using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.37.0")]
internal class AddTenantCustomClassificationTableToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Add TenantCustomClassification table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(16794888u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddTenantCustomClassificationTable);
	}
}
