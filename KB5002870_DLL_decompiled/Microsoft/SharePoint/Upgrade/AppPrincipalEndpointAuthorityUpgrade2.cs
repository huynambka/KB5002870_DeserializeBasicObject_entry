using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.21.0")]
internal class AppPrincipalEndpointAuthorityUpgrade2 : AppManagementServiceDatabaseAction
{
	private static string s_sql = "\r\n            UPDATE [dbo].[AM_AppPrincipals]\r\n            SET Realm = CASE WHEN RIGHT(Realm, 1) = N'/' THEN LEFT(Realm, LEN(Realm)-1) ELSE Realm END\r\n            ";

	public override string Description => "Fix the Realm value of app principals.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458210u, string.Format(CultureInfo.InvariantCulture, "Fix value of Realm column in AM_AppPrincipals table."));
		ExecuteDataDefinitionMethod(SqlSession, s_sql);
	}
}
