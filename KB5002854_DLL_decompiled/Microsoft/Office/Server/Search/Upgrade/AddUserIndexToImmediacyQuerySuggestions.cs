using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.96.0")]
internal class AddUserIndexToImmediacyQuerySuggestions : SearchAdminDatabaseAction
{
	public override string Description => "Add username index to MSSQLogQuerySuggestion and tenant id to user preferences";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455706u, string.Format(CultureInfo.InvariantCulture, "AddUserIndexToImmediacyQuerySuggestions in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQuerySuggestion')\r\n           AND name = N'IX_MSSQLogQuerySuggestion_UserQuery')\r\n    BEGIN\r\n        DROP INDEX dbo.MSSQLogQuerySuggestion.IX_MSSQLogQuerySuggestion_UserQuery\r\n    END\r\nGO\r\n\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQuerySuggestion') AND name = N'IX_MSSQLogQuerySuggestion_UserQuery') \r\n    CREATE NONCLUSTERED INDEX IX_MSSQLogQuerySuggestion_UserQuery ON dbo.MSSQLogQuerySuggestion([tenantId], [siteGuid], [webGuid], [sourceId], [userName]) ON [PRIMARY]\r\nGO\r\n");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSUserPreference' AND COLUMN_NAME = 'TenantId')\r\nBEGIN\r\n    ALTER TABLE dbo.MSSUserPreference ADD [TenantId] [UNIQUEIDENTIFIER] NULL\r\nEND\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUserPreference')\r\n            AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\nBEGIN\r\n    ALTER TABLE dbo.MSSUserPreference\r\n    DROP CONSTRAINT PK_MSSUserPreference\r\nEND\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference')\r\n            AND name = 'IX_MSSUserPreference')\r\nDROP INDEX dbo.MSSUserPreference.IX_MSSUserPreference\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference')\r\n            AND name = 'IX_MSSUserPreference')\r\nBEGIN\r\n    CREATE CLUSTERED INDEX IX_MSSUserPreference ON dbo.MSSUserPreference([TenantId], [UserId]) ON [PRIMARY]\r\nEND\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference')\r\n           AND name = N'IX_UserName')\r\n    BEGIN\r\n        DROP INDEX dbo.MSSUserPreference.IX_UserName\r\n    END\r\nGO\r\n\r\nALTER TABLE dbo.MSSUserPreference ALTER COLUMN [UserName] NVARCHAR(420)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference')\r\n           AND name = N'IX_UserName')\r\n    CREATE NONCLUSTERED INDEX IX_UserName ON dbo.MSSUserPreference([TenantId], [UserName]) ON [PRIMARY]\r\nGO\r\n\r\n");
	}
}
