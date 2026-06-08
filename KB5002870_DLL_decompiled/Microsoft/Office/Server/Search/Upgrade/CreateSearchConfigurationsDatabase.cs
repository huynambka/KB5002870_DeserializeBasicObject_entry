using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.85.0")]
internal class CreateSearchConfigurationsDatabase : SearchAdminDatabaseAction
{
	public override string Description => "Create objects for Search Component Configurations";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455696u, string.Format(CultureInfo.InvariantCulture, "Create Tables for Search Component Configurations '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CreateMSSSearchConfigsObjects);
	}
}
