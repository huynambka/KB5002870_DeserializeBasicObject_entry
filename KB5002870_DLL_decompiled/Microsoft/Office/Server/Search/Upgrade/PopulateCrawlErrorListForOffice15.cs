using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.23.0")]
internal class PopulateCrawlErrorListForOffice15 : SearchAdminDatabaseAction
{
	public override string Description => "Truncate Tables and Populate Error List";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455569u, string.Format(CultureInfo.InvariantCulture, "Updating old tables to schema of Office 15  '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\nTRUNCATE TABLE dbo.MSSCrawlHistory\r\nTRUNCATE TABLE dbo.MSSCrawlComponentsState\r\nTRUNCATE TABLE dbo.MSSCrawlComponentsStateTemp\r\nTRUNCATE TABLE dbo.MSSCrawlComponentsStateLog\r\nTRUNCATE TABLE dbo.MSSCrawlAdminHostList\r\nTRUNCATE TABLE dbo.MSSCrawlNextDocID\r\nTRUNCATE TABLE dbo.MSSCrawlDocIDChunks\r\nTRUNCATE TABLE dbo.MSSPartitionChangeState\r\nTRUNCATE TABLE dbo.MSSPartitionMoveStates\r\nTRUNCATE TABLE dbo.MSSPartitionSplitStates\r\nTRUNCATE TABLE dbo.MSSCrawlStoresState\r\nTRUNCATE TABLE dbo.MSSCrawlErrorList \r\nTRUNCATE TABLE dbo.MSSCrawlDeletedErrorList \r\nTRUNCATE TABLE dbo.MSSStatusChange\r\nTRUNCATE TABLE dbo.MSSConfigTransactions\r\nTRUNCATE TABLE dbo.MSSCrawlMasterPartitions\r\nTRUNCATE TABLE dbo.MSSCrawlPartitions\r\nTRUNCATE TABLE dbo.MSSMiniCrawls\r\nGO\r\n");
		((SPAction)this).Log.DebugTag(2455570u, string.Format(CultureInfo.InvariantCulture, "PopulateErrorListSearchAdminDatabaseAction upgrade on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPAction)this).Log.DebugTag(2455571u, "PopulateErrorListSearchAdminDatabaseAction start");
		ApplicationAdminDatabaseManager applicationAdminDatabaseManager = new ApplicationAdminDatabaseManager((TransactionalSqlSession)(object)((SPDatabaseAction)this).SqlSession);
		applicationAdminDatabaseManager.InstallErrorCodes();
		((SPAction)this).Log.DebugTag(2455572u, "PopulateErrorListSearchAdminDatabaseAction completed");
		string[][] array = new string[7][]
		{
			new string[2] { "Replace Protocols", "\r\n\r\nDECLARE @ProtocolPrefix nvarchar(100) = '%\\Gather\\%\\Protocols'\r\nDECLARE @ProtocolSuffix nvarchar(100) = '%'\r\nDECLARE @ProgIdSuffix  nvarchar(100) ='%\\ProgIdHandler'\r\n\r\nCREATE TABLE #ReplaceProtocols (OldProtocol nvarchar(100), NewProtocol nvarchar(100) , ProgId nvarchar(100))\r\n\r\nINSERT INTO #ReplaceProtocols ( OldProtocol , NewProtocol , ProgId)\r\nVALUES\r\n    ('\\Rb\\','\\Sitemap\\' , 'OSearch15.SitemapHandler.1'),\r\n    ('\\Rbs\\','\\Sitemaps\\', 'OSearch15.SitemapHandler.1'),\r\n    ('\\sps\\','\\topicpages\\', 'OSearch15.ConnectorProtocolHandler.1')\r\n\r\nUPDATE dbo.MSSConfiguration\r\n    SET MSSConfiguration.Value = ProtocolList.ProgId,\r\n        MSSConfiguration.LastModified = GETUTCDATE()\r\nFROM #ReplaceProtocols ProtocolList\r\nCROSS APPLY MSSConfiguration\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n    LIKE @ProtocolPrefix + ProtocolList.OldProtocol COLLATE DATABASE_DEFAULT + @ProgIdSuffix\r\n\r\nUPDATE dbo.MSSConfiguration\r\n    SET MSSConfiguration.Name = \r\n            REPLACE( MSSConfiguration.Name COLLATE DATABASE_DEFAULT , ProtocolList.OldProtocol , ProtocolList.NewProtocol) ,\r\n        MSSConfiguration.LastModified = GETUTCDATE()\r\nFROM #ReplaceProtocols ProtocolList\r\nCROSS APPLY MSSConfiguration\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n    LIKE @ProtocolPrefix + ProtocolList.OldProtocol COLLATE DATABASE_DEFAULT + @ProtocolSuffix\r\n\r\nDROP TABLE #ReplaceProtocols \r\nGO\r\n\r\n" },
			new string[2] { "Upgrade Protocols", "\r\n\r\nCREATE TABLE #UpgradeProtocols (OldProtocol nvarchar(100), NewProtocol nvarchar(100) , Pattern nvarchar(100))\r\n\r\nINSERT INTO #UpgradeProtocols ( OldProtocol , NewProtocol , Pattern)\r\nVALUES\r\n    ('OSearch14.ConnectorProtocolHandler.1','OSearch15.ConnectorProtocolHandler.1' , '%Gather\\%\\Protocols\\%\\ProgIdHandler'),\r\n    ('OSearch14.FileHandler.1','OSearch15.FileHandler.1', '%Gather\\%\\Protocols\\%\\ProgIdHandler'),\r\n    ('OSearch14.HttpHandler.1','OSearch15.HttpHandler.1', '%Gather\\%\\Protocols\\%\\ProgIdHandler'),\r\n    ('OSearch14.MatrixHandler.1','OSearch15.MatrixHandler.1', '%Gather\\%\\Protocols\\%\\ProgIdHandler'),\r\n    ('OSearch14.STS3Handler.1','OSearch15.STS3Handler.1', '%Gather\\%\\Protocols\\%\\ProgIdHandler'),\r\n    ('OSearch14.Gatherer.1','OSearch15.Gatherer.1', '%Gathering Manager\\GathererPlugin')\r\n\r\nUPDATE dbo.MSSConfiguration\r\n    SET MSSConfiguration.Value = ProtocolList.NewProtocol ,\r\n        MSSConfiguration.LastModified = GETUTCDATE()\r\nFROM dbo.MSSConfiguration\r\nINNER JOIN #UpgradeProtocols ProtocolList ON\r\nconvert(nvarchar(100),MSSConfiguration.Value) = ProtocolList.OldProtocol\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT LIKE  ProtocolList.Pattern COLLATE DATABASE_DEFAULT \r\n\r\nDROP TABLE #UpgradeProtocols \r\nGO\r\n\r\n" },
			new string[2] { "Remove Protocols", "\r\n\r\nDECLARE @ProtocolPrefix nvarchar(100) = '%\\Gather\\%\\Protocols'\r\nDECLARE @ProtocolSuffix nvarchar(100) = '%'\r\n\r\nCREATE TABLE #RemoveProtocols (OldProtocol nvarchar(100))\r\n\r\nINSERT INTO #RemoveProtocols ( OldProtocol)\r\nVALUES\r\n    ('\\sts\\'),\r\n    ('\\sts2\\'),\r\n    ('\\sts2s\\')\r\n\r\nDELETE dbo.MSSConfiguration\r\nFROM #RemoveProtocols ProtocolList\r\nCROSS APPLY MSSConfiguration\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n    LIKE @ProtocolPrefix + ProtocolList.OldProtocol COLLATE DATABASE_DEFAULT + @ProtocolSuffix\r\n\r\nDROP TABLE #RemoveProtocols \r\nGO\r\n\r\n" },
			new string[2] { "Update Plugins", "\r\n\r\nDELETE dbo.MSSConfiguration WHERE Name LIKE '%\\Gathering Manager\\Projects\\%\\ActivePlugins\\%\\%' \r\nDELETE dbo.MSSConfiguration WHERE Name LIKE '%\\Gathering Manager\\Projects\\%\\Plugins\\%\\%' and Name NOT LIKE '%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\%' \r\nDELETE dbo.MSSConfiguration WHERE Name LIKE '%\\Gathering Manager\\PluginManagers\\%\\%' and Name NOT LIKE '%\\Gathering Manager\\PluginManagers\\0\\%'\r\nDELETE dbo.MSSConfiguration WHERE Name LIKE '%\\Gatherer Archival Plugin\\%'\r\n\r\nCREATE TABLE #ReplacePlugins (PathPattern nvarchar(100), Value sql_variant)\r\n\r\nINSERT INTO #ReplacePlugins  (PathPattern , Value )\r\nVALUES \r\n    ('%\\ActivePlugins\\NewPluginIdentifier' , 1),\r\n    ('%\\AnchorProject\\Plugins\\NewPluginIdentifier' , 1),\r\n    ('%\\Portal_Content\\Plugins\\NewPluginIdentifier', 2),\r\n    ('%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\' , 0),\r\n    ('%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\CreationFlags', 0),\r\n    ('%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\PluginIdentifier', 0),\r\n    ('%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\Disabled', 0)\r\n    \r\nINSERT INTO #ReplacePlugins (PathPattern , Value )\r\nVALUES \r\n    ('%\\Gathering Manager\\Projects\\Portal_Content\\Plugins\\0\\ProgId', 'OSearch15.ContentPI.1'),\r\n    ('%\\Gathering Manager\\PluginManagers\\0\\ProgId', 'OSearch15.ContentPI.1')\r\n\r\nUPDATE dbo.MSSConfiguration\r\n    SET MSSConfiguration.Value = Plugins.Value,\r\n        MSSConfiguration.LastModified = GETUTCDATE()\r\nFROM #ReplacePlugins Plugins\r\nCROSS APPLY MSSConfiguration\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n    LIKE Plugins.PathPattern COLLATE DATABASE_DEFAULT \r\n\r\nDROP TABLE #ReplacePlugins\r\nGO\r\n\r\n" },
			new string[2] { "Cleanup ContentSources", "\r\n\r\nCREATE TABLE #CleanupContentSources ( PathSuffix nvarchar(100))\r\n\r\nINSERT INTO #CleanupContentSources  (PathSuffix )\r\nVALUES \r\n    ('LastCrawlDeletes' ),\r\n    ('LastCrawlErrors' ),\r\n    ('LastCrawlId'),\r\n    ('LastCrawlLevelHighErrors'),\r\n    ('LastCrawlSuccesses'),\r\n    ('LastCrawlTime'),\r\n    ('LastCrawlWarnings'),\r\n    ('LastStartCrawlTime')\r\n\r\nDELETE dbo.MSSConfiguration\r\nFROM #CleanupContentSources \r\nCROSS APPLY MSSConfiguration\r\nWHERE MSSConfiguration.Name COLLATE DATABASE_DEFAULT \r\n    LIKE '%\\Gather\\%\\ContentSources\\%\\' + #CleanupContentSources.PathSuffix COLLATE DATABASE_DEFAULT \r\n    \r\nDROP TABLE #CleanupContentSources\r\nGO\r\n\r\n" },
			new string[2] { "Update CatalogUrls", "\r\nUPDATE dbo.MSSConfiguration\r\n    SET Value = REPLACE( convert(nvarchar(100),Value ), '\\14.0\\' , '\\15.0\\'),\r\n        LastModified = GETUTCDATE()\r\nWHERE Name like '%\\CatalogNames\\%\\CatalogURL' or Name like '%\\Gathering Manager\\DefaultCatalogConfigUrl'\r\nGO\r\n\r\n" },
			new string[2] { "Convert O14 BigInts to O15 ints", "\r\nUPDATE dbo.MSSConfiguration set \r\n    Value = CONVERT(int, Value)\r\nWHERE SQL_VARIANT_PROPERTY(Value , 'BaseType') in ('bigint') and \r\nValue between -2147483648 and 2147483647\r\nGO\r\n\r\n" }
		};
		string[][] array2 = array;
		foreach (string[] array3 in array2)
		{
			string text = array3[0];
			string text2 = array3[1];
			((SPAction)this).Log.DebugTag(2455573u, string.Format(CultureInfo.InvariantCulture, "Upgrade: Starting Action {0} on database '{1}'.", new object[2]
			{
				text,
				base.DatabaseSequence.SearchDatabase.FullName
			}));
			((SPDatabaseAction)this).ExecuteSql(text2);
			((SPAction)this).Log.DebugTag(2455574u, string.Format(CultureInfo.InvariantCulture, "Upgrade: Completed Action {0} upgrade on database '{1}'.", new object[2]
			{
				text,
				base.DatabaseSequence.SearchDatabase.FullName
			}));
		}
	}
}
