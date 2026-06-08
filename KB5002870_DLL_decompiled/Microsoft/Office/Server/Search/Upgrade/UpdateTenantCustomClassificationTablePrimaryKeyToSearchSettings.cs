using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.83.0")]
internal class UpdateTenantCustomClassificationTablePrimaryKeyToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Update the primary key of the MSSTenantCustomClassification Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(23726103u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.UpdateTenantCustomClassificationTablePrimayKey);
	}
}
