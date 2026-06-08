using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.7.0")]
internal class AppManagementAddRealmToAppPrincipals : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                           WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'Realm')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD Realm nvarchar(255) NULL\r\n            END\r\n            ";

	public override string Description => "Add Realm column to AM_AppPrincipals table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458190u, string.Format(CultureInfo.InvariantCulture, "Add Realm to AM_AppPrincipals table"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id\r\n                           WHERE sysobjects.name='AM_AppPrincipals' and syscolumns.name = 'Realm')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipals] ADD Realm nvarchar(255) NULL\r\n            END\r\n            ");
	}
}
