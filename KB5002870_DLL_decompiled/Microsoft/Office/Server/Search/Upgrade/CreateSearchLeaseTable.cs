using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.86.0")]
internal class CreateSearchLeaseTable : SearchAdminDatabaseAction
{
	public override string Description => "Create objects for Search Cluster Lease Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455697u, string.Format(CultureInfo.InvariantCulture, "Create Tables for Search Cluster Lease Table", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CreateMSSSearchLeaseObjects);
	}
}
