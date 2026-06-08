using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class AppManagementScaleOutLoggingUpgrade : AppManagementServiceDatabaseAction
{
	private const string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      ScaleOutDatabaseId uniqueidentifier DEFAULT NEWID() NOT NULL\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[ScaleOutLog]\r\n                (\r\n                    [MinorActionType] tinyint NOT NULL,\r\n                    [MajorActionType] tinyint NOT NULL,\r\n                    [CorrelationId] uniqueidentifier NOT NULL,\r\n                    [SubRangePoint] varbinary(33) NULL,\r\n                    [RangeLimitPoint] varbinary(33) NULL,\r\n                    [Details] nvarchar(max) NULL,\r\n                    [TimeCompleted] datetime NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND name = 'ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType] ON [dbo].[ScaleOutLog] ([MajorActionType], [CorrelationId], [RangeLimitPoint], [MinorActionType]) \r\n            END\r\n            ";

	public override string Description => "Schema changes introduced by the scale out logging.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458186u, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out logging."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      ScaleOutDatabaseId uniqueidentifier DEFAULT NEWID() NOT NULL\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[ScaleOutLog]\r\n                (\r\n                    [MinorActionType] tinyint NOT NULL,\r\n                    [MajorActionType] tinyint NOT NULL,\r\n                    [CorrelationId] uniqueidentifier NOT NULL,\r\n                    [SubRangePoint] varbinary(33) NULL,\r\n                    [RangeLimitPoint] varbinary(33) NULL,\r\n                    [Details] nvarchar(max) NULL,\r\n                    [TimeCompleted] datetime NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND name = 'ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType] ON [dbo].[ScaleOutLog] ([MajorActionType], [CorrelationId], [RangeLimitPoint], [MinorActionType]) \r\n            END\r\n            ");
	}
}
