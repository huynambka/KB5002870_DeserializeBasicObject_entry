using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BA RID: 12474
	[TargetSchemaVersion("15.0.3.0")]
	internal class AppManagementScaleOutLoggingUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B65 RID: 39781
		// (get) Token: 0x0601E3CD RID: 123853 RVA: 0x00A77A7E File Offset: 0x00A75C7E
		public override string Description
		{
			get
			{
				return "Schema changes introduced by the scale out logging.";
			}
		}

		// Token: 0x0601E3CE RID: 123854 RVA: 0x00A77A85 File Offset: 0x00A75C85
		public override void Upgrade()
		{
			base.Log.DebugTag(2458186U, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out logging.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      ScaleOutDatabaseId uniqueidentifier DEFAULT NEWID() NOT NULL\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[ScaleOutLog]\r\n                (\r\n                    [MinorActionType] tinyint NOT NULL,\r\n                    [MajorActionType] tinyint NOT NULL,\r\n                    [CorrelationId] uniqueidentifier NOT NULL,\r\n                    [SubRangePoint] varbinary(33) NULL,\r\n                    [RangeLimitPoint] varbinary(33) NULL,\r\n                    [Details] nvarchar(max) NULL,\r\n                    [TimeCompleted] datetime NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND name = 'ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType] ON [dbo].[ScaleOutLog] ([MajorActionType], [CorrelationId], [RangeLimitPoint], [MinorActionType]) \r\n            END\r\n            ");
		}

		// Token: 0x040192D9 RID: 103129
		private const string EnsureChangesSql = "\r\n            ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      ScaleOutDatabaseId uniqueidentifier DEFAULT NEWID() NOT NULL\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[ScaleOutLog]\r\n                (\r\n                    [MinorActionType] tinyint NOT NULL,\r\n                    [MajorActionType] tinyint NOT NULL,\r\n                    [CorrelationId] uniqueidentifier NOT NULL,\r\n                    [SubRangePoint] varbinary(33) NULL,\r\n                    [RangeLimitPoint] varbinary(33) NULL,\r\n                    [Details] nvarchar(max) NULL,\r\n                    [TimeCompleted] datetime NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND name = 'ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType] ON [dbo].[ScaleOutLog] ([MajorActionType], [CorrelationId], [RangeLimitPoint], [MinorActionType]) \r\n            END\r\n            ";
	}
}
