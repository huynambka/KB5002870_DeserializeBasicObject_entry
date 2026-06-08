using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.30.0")]
internal class AddSchemaConfigurationTable : SearchAdminDatabaseAction
{
	public override string Description => "Add Schema Configuration Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5252701u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddSchemaConfigurationTable);
	}
}
