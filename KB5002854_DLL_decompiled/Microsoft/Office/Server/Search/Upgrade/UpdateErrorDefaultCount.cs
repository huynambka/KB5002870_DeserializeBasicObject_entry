using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.117.0")]
internal class UpdateErrorDefaultCount : SearchAdminDatabaseAction
{
	public override string Description => "Updating default error count for Search applications from 14 to 15 upgrade";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455755u, string.Format(CultureInfo.InvariantCulture, "Updating default error count for Search applications from 14 to 15 upgrade on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\n        CREATE TABLE #UpdateErrorCountDefaults (PathPattern nvarchar(100), OldValue sql_variant, NewValue sql_variant)\r\n\r\n        INSERT INTO #UpdateErrorCountDefaults  (PathPattern , OldValue, NewValue )\r\n        VALUES \r\n            ('%\\Gathering Manager\\RecrawlErrorCount' , 10, 5),\r\n            ('%\\Gathering Manager\\RecrawlErrorInterval' , 360, 120),\r\n            ('%\\Gathering Manager\\ErrorCountAllowed' , 100, 15),\r\n            ('%\\Gathering Manager\\ErrorIntervalAllowed' , 1440, 360),\r\n            ('%\\Gathering Manager\\ErrorDeleteCountAllowed' , 30, 10),\r\n            ('%\\Gathering Manager\\ErrorDeleteIntervalAllowed' , 720, 240)\r\n\r\n        UPDATE dbo.MSSConfiguration\r\n            SET MSSConfiguration.Value = ErrorDefaults.NewValue,\r\n                MSSConfiguration.LastModified = GETUTCDATE()\r\n        FROM #UpdateErrorCountDefaults ErrorDefaults\r\n        CROSS APPLY MSSConfiguration\r\n        WHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n            LIKE ErrorDefaults.PathPattern COLLATE DATABASE_DEFAULT \r\n        AND MSSConfiguration.Value = ErrorDefaults.OldValue\r\n\r\n        DROP TABLE #UpdateErrorCountDefaults\r\n        GO\r\n");
	}
}
