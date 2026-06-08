using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D0 RID: 12496
	[TargetSchemaVersion("15.0.25.0")]
	internal class AppManagementAppSubTypeAddition : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B7B RID: 39803
		// (get) Token: 0x0601E41A RID: 123930 RVA: 0x00A782D6 File Offset: 0x00A764D6
		public override string Description
		{
			get
			{
				return "Schema changes introduced for storing app sub types.";
			}
		}

		// Token: 0x0601E41B RID: 123931 RVA: 0x00A782E0 File Offset: 0x00A764E0
		public override void Upgrade()
		{
			base.Log.DebugTag(2458243U, string.Format(CultureInfo.InvariantCulture, "Adding the column AppSubType to the AM_LicensedAppInfo table and populating the column with a default value for already existing licenses.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] ADD AppSubType bigint NULL;\r\n            ");
			base.ExecuteDataDefinitionMethod(this.SqlSession, AppManagementAppSubTypeAddition.EnsureChangesSql2);
		}

		// Token: 0x040192F3 RID: 103155
		private const string EnsureChangesSql = "\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] ADD AppSubType bigint NULL;\r\n            ";

		// Token: 0x040192F4 RID: 103156
		private static string EnsureChangesSql2 = "\r\n\r\n            UPDATE [dbo].[AM_LicensedAppInfo]\r\n            SET [AppSubType] = 16 /*SPApp*/\r\n            FROM [dbo].[AM_LicensedAppInfo];\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] \r\n                ALTER COLUMN \r\n                    [AppSubType] bigint NOT NULL;\r\n            ";
	}
}
