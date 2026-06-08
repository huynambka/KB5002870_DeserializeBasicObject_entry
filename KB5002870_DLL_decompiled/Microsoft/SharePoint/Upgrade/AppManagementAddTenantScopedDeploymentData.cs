using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.14.0")]
internal class AppManagementAddTenantScopedDeploymentData : AppManagementServiceDatabaseAction
{
	private static string s_sql = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'AppInstanceId')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD AppInstanceId uniqueidentifier NULL\r\n            END    \r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'DeploymentData')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD DeploymentData nvarchar(max) NULL\r\n            END            \r\n            ";

	public override string Description => "Add tenant scoped deployment data to AM_AppPrincipals table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458201u, string.Format(CultureInfo.InvariantCulture, "Changing the AM_AppPrincipals tablle to add AppInstanceId and DeploymentData column."));
		ExecuteDataDefinitionMethod(SqlSession, s_sql);
	}
}
