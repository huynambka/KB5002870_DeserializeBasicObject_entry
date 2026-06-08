using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BD RID: 12477
	[TargetSchemaVersion("15.0.6.0")]
	internal class AppManagementScaleOutDataMoveSPOIntegrationUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B68 RID: 39784
		// (get) Token: 0x0601E3D7 RID: 123863 RVA: 0x00A77B5F File Offset: 0x00A75D5F
		public override string Description
		{
			get
			{
				return "Schema changes introduced by the scale out data move SPO integration.";
			}
		}

		// Token: 0x0601E3D8 RID: 123864 RVA: 0x00A77B66 File Offset: 0x00A75D66
		public override void Upgrade()
		{
			base.Log.DebugTag(2458189U, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out data move.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart_RangeEnd')\r\n            BEGIN\r\n                DROP INDEX [DataRange_RangeStart_RangeEnd] ON [dbo].[DataRange]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [DataRange_RangeStart] ON [dbo].[DataRange] ([RangeStart]) \r\n            END\r\n\r\n            ALTER TABLE [dbo].[ScaleOutLog]\r\n                ADD\r\n                    TimeStarted datetime NOT NULL DEFAULT 0\r\n            ");
		}

		// Token: 0x040192DC RID: 103132
		private const string EnsureChangesSql = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart_RangeEnd')\r\n            BEGIN\r\n                DROP INDEX [DataRange_RangeStart_RangeEnd] ON [dbo].[DataRange]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart')\r\n            BEGIN\r\n                CREATE UNIQUE CLUSTERED INDEX [DataRange_RangeStart] ON [dbo].[DataRange] ([RangeStart]) \r\n            END\r\n\r\n            ALTER TABLE [dbo].[ScaleOutLog]\r\n                ADD\r\n                    TimeStarted datetime NOT NULL DEFAULT 0\r\n            ";
	}
}
