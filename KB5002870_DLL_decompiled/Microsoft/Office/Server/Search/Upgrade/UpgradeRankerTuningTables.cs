using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.31.0")]
internal class UpgradeRankerTuningTables : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade for tables required for Ranker Tuning";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455586u, string.Format(CultureInfo.InvariantCulture, "Upgrade tables required for Ranker Tuning in Admin DB '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\nUPDATE dbo.MSSRankingModels \r\nSET\r\n    IsBuiltIn = 1,\r\n    LastModified = CURRENT_TIMESTAMP\r\nWHERE ModelId IN ( \r\n'8F6FD0BC-06F9-43cf-BBAB-08C377E083F4',\r\n'DF3C3C51-B41F-4cbc-9B1A-C3B0ED40D4F0',\r\n'97CBCEBD-037C-4346-9BC4-582D8C560204',\r\n'D9BFB1A1-9036-4627-83B2-BBD9983AC8A1',\r\n'4790B250-E2AF-4E4A-8136-600739EE3163',\r\n'0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53',\r\n'5DF7BA10-55D6-4da1-B55F-896F7BCB486B',\r\n'C8BDD081-7379-4c71-AAC8-61B6AA6E25A6',\r\n'02B657FE-924F-4b2b-BB91-4A12BAF9929A',\r\n'D4AC6500-D1D0-48AA-86D4-8FE9A57A74AF',\r\n'B63AD0FD-3AB4-490D-B556-379DC4A52422'\r\n)\r\nGO\r\n    ");
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SchemaUpgradeForRankerTuning);
	}
}
