using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.25.0")]
internal class AppManagementAppSubTypeAddition : AppManagementServiceDatabaseAction
{
	private const string EnsureChangesSql = "\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] ADD AppSubType bigint NULL;\r\n            ";

	private static string EnsureChangesSql2 = "\r\n\r\n            UPDATE [dbo].[AM_LicensedAppInfo]\r\n            SET [AppSubType] = 16 /*SPApp*/\r\n            FROM [dbo].[AM_LicensedAppInfo];\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] \r\n                ALTER COLUMN \r\n                    [AppSubType] bigint NOT NULL;\r\n            ";

	public override string Description => "Schema changes introduced for storing app sub types.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458243u, string.Format(CultureInfo.InvariantCulture, "Adding the column AppSubType to the AM_LicensedAppInfo table and populating the column with a default value for already existing licenses."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n\r\n            ALTER TABLE [dbo].[AM_LicensedAppInfo] ADD AppSubType bigint NULL;\r\n            ");
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql2);
	}
}
