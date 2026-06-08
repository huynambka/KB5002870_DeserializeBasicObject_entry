using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C9 RID: 12489
	[TargetSchemaVersion("15.0.18.0")]
	internal class CleanUpAppMonitoringTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B74 RID: 39796
		// (get) Token: 0x0601E402 RID: 123906 RVA: 0x00A78041 File Offset: 0x00A76241
		public override string Description
		{
			get
			{
				return "Cleaning up am_apps table(app-monitoring) and related tvfs and procs";
			}
		}

		// Token: 0x0601E403 RID: 123907 RVA: 0x00A78048 File Offset: 0x00A76248
		public override void Upgrade()
		{
			base.Log.DebugTag(2458206U, string.Format(CultureInfo.InvariantCulture, "Running upgrade action to cleanup am_apps (appmonitoring), related tvfs and sproc", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            exec ('ALTER FUNCTION [dbo].[fn_GetAllPartitions]\r\n                                    (\r\n                                    )\r\n                                    RETURNS TABLE AS RETURN\r\n                                        SELECT CompositePartitionKey, 1 AS Weight FROM AM_AppPrincipals WITH(NOLOCK)\r\n                                        UNION SELECT CompositePartitionKey, 1 AS Weight FROM AM_LicensedAppInfo WITH(NOLOCK)\r\n                                        UNION SELECT CompositePartitionKey, 1 AS Weight FROM AM_DeploymentIds WITH(NOLOCK);\r\n                        ')\r\n\r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AM_Apps]') AND type in (N'U'))\r\n            BEGIN\r\n                DROP TABLE [dbo].[AM_Apps]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[proc_AM_AddApp]') AND type in (N'P', N'PC'))\r\n            BEGIN\r\n                DROP PROCEDURE [dbo].[proc_AM_AddApp]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_CompositePartitionKey]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_Range_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_Range_CompositePartitionKey]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_UpdLock_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_UpdLock_CompositePartitionKey]\r\n            END\r\n            ");
		}

		// Token: 0x040192EB RID: 103147
		private const string sqlstr = "\r\n            exec ('ALTER FUNCTION [dbo].[fn_GetAllPartitions]\r\n                                    (\r\n                                    )\r\n                                    RETURNS TABLE AS RETURN\r\n                                        SELECT CompositePartitionKey, 1 AS Weight FROM AM_AppPrincipals WITH(NOLOCK)\r\n                                        UNION SELECT CompositePartitionKey, 1 AS Weight FROM AM_LicensedAppInfo WITH(NOLOCK)\r\n                                        UNION SELECT CompositePartitionKey, 1 AS Weight FROM AM_DeploymentIds WITH(NOLOCK);\r\n                        ')\r\n\r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AM_Apps]') AND type in (N'U'))\r\n            BEGIN\r\n                DROP TABLE [dbo].[AM_Apps]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[proc_AM_AddApp]') AND type in (N'P', N'PC'))\r\n            BEGIN\r\n                DROP PROCEDURE [dbo].[proc_AM_AddApp]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_CompositePartitionKey]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_Range_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_Range_CompositePartitionKey]\r\n            END\r\n            \r\n            IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TVF_AM_Apps_UpdLock_CompositePartitionKey]') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT'))\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_Apps_UpdLock_CompositePartitionKey]\r\n            END\r\n            ";
	}
}
