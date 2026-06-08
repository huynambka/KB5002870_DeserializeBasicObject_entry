using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.24.0")]
internal class AppManagementAddAppAttirbutionColumns : AppManagementServiceDatabaseAction
{
	private static string s_sql = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipalAppInstances' and syscolumns.name = 'ProductId')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD ProductId uniqueidentifier NULL\r\n            END    \r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipalAppInstances' and syscolumns.name = 'AssetId')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD AssetId nvarchar(16) NULL\r\n            END            \r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipalAppInstances' and syscolumns.name = 'ContentMarket')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD ContentMarket nvarchar(10) NULL\r\n            END            \r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipalAppInstances' and syscolumns.name = 'AppSource')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD AppSource tinyint NOT NULL DEFAULT 0   \r\n                \r\n                DECLARE @cons_name sysname\r\n                \r\n                SELECT @cons_name = d.name\r\n                FROM sys.default_constraints AS d\r\n                INNER JOIN sys.columns AS c\r\n                ON d.parent_column_id = c.column_id\r\n                WHERE d.parent_object_id = OBJECT_ID(N'AM_AppPrincipalAppInstances', N'U')\r\n                AND c.name = 'AppSource';\r\n\r\n                DECLARE @Cmd NVARCHAR(2024)\r\n                SET @Cmd = 'ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] DROP CONSTRAINT ' + @cons_name\r\n                Exec(@Cmd)\r\n            END\r\n            ";

	public override string Description => "Adding columns for app attribtuion FC AM_AppPrincipalAppInstances table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458242u, string.Format(CultureInfo.InvariantCulture, "Adding coloumns for App attribution FC."));
		ExecuteDataDefinitionMethod(SqlSession, s_sql);
	}
}
