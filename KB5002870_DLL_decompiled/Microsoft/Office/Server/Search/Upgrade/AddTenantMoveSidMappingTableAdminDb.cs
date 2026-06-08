using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.70.0")]
internal class AddTenantMoveSidMappingTableAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Add Tenant Move SID Mapping Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8730065u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddTenantMoveSidMappingTableSql);
	}
}
