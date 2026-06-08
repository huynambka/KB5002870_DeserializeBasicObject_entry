using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.17.0")]
internal class AddIndexesOnPropertyAccessTables : SearchAdminDatabaseAction
{
	public override string Description => "Adds indexes for property access tables in schema database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4756176u, string.Format(CultureInfo.InvariantCulture, "Adds indexes for property access tables in schema database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSManagedPropertyAccess') AND name = N'IX_MSSManagedPropertyAccess_SchemaId') \r\n    CREATE NONCLUSTERED INDEX IX_MSSManagedPropertyAccess_SchemaId ON dbo.MSSManagedPropertyAccess([SchemaId])\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawledPropertyAccess') AND name = N'IX_MSSCrawledPropertyAccess_SchemaId') \r\n    CREATE NONCLUSTERED INDEX IX_MSSCrawledPropertyAccess_SchemaId ON dbo.MSSCrawledPropertyAccess([SchemaId])\r\nGO\r\n");
	}
}
