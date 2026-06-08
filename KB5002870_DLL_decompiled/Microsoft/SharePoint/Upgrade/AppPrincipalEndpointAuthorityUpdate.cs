using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.20.0")]
internal class AppPrincipalEndpointAuthorityUpdate : AppManagementServiceDatabaseAction
{
	private static string s_sql = "\r\n            ALTER TABLE [dbo].[AM_AppPrincipals] \r\n                ALTER COLUMN [Realm] nvarchar(4000) NULL\r\n            ";

	private static string s_sql2 = "\r\n            UPDATE [dbo].[AM_AppPrincipals]\r\n            SET Realm = REPLACE(REPLACE(Realm, N'http://', N''), N'https://', N'')\r\n            ";

	public override string Description => "Alter the size of Realm column for app principal table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458208u, string.Format(CultureInfo.InvariantCulture, "Alter Realm column size in AM_AppPrincipals table."));
		ExecuteDataDefinitionMethod(SqlSession, s_sql);
		base.Log.DebugTag(2458209u, string.Format(CultureInfo.InvariantCulture, "Remove http:// or https:// from Realm column in AM_AppPrincipals table"));
		ExecuteDataDefinitionMethod(SqlSession, s_sql2);
	}
}
