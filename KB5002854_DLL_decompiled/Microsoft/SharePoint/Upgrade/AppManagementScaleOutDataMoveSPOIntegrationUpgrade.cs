using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.6.0")]
internal class AppManagementScaleOutDataMoveSPOIntegrationUpgrade : AppManagementServiceDatabaseAction
{
	private const string EnsureChangesSql = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart_RangeEnd')\r\n            BEGIN\r\n                DROP INDEX [DataRange_RangeStart_RangeEnd] ON [dbo].[DataRange]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [DataRange_RangeStart] ON [dbo].[DataRange] ([RangeStart]) \r\n            END\r\n\r\n            ALTER TABLE [dbo].[ScaleOutLog]\r\n                ADD\r\n                    TimeStarted datetime NOT NULL DEFAULT 0\r\n            ";

	public override string Description => "Schema changes introduced by the scale out data move SPO integration.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458189u, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out data move."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart_RangeEnd')\r\n            BEGIN\r\n                DROP INDEX [DataRange_RangeStart_RangeEnd] ON [dbo].[DataRange]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [DataRange_RangeStart] ON [dbo].[DataRange] ([RangeStart]) \r\n            END\r\n\r\n            ALTER TABLE [dbo].[ScaleOutLog]\r\n                ADD\r\n                    TimeStarted datetime NOT NULL DEFAULT 0\r\n            ");
	}
}
