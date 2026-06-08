using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.13.0")]
internal class AppManagementAddAppsTable : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_Apps](\r\n                    [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                    [AppName] [nvarchar](1024) NOT NULL,\r\n                    [AssetId] [nvarchar](14) NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_Apps_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_Apps] ADD CONSTRAINT AM_Apps_CompositePartitionKey PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ";

	public override string Description => "Add AM_Apps table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458200u, string.Format(CultureInfo.InvariantCulture, "Add AM_Apps table"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_Apps](\r\n                    [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                    [AppName] [nvarchar](1024) NOT NULL,\r\n                    [AssetId] [nvarchar](14) NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_Apps_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_Apps] ADD CONSTRAINT AM_Apps_CompositePartitionKey PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ");
	}
}
