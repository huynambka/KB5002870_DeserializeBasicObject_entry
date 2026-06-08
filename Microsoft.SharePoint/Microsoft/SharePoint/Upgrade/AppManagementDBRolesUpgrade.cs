using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C0 RID: 12480
	[TargetSchemaVersion("15.0.9.0")]
	internal class AppManagementDBRolesUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B6B RID: 39787
		// (get) Token: 0x0601E3E1 RID: 123873 RVA: 0x00A77C40 File Offset: 0x00A75E40
		public override string Description
		{
			get
			{
				return "Schema changes to remove AppManagement_Application_Pool database role.";
			}
		}

		// Token: 0x0601E3E2 RID: 123874 RVA: 0x00A77C47 File Offset: 0x00A75E47
		public override void Upgrade()
		{
			base.Log.DebugTag(2458192U, string.Format(CultureInfo.InvariantCulture, "Removing AppManagement_Application_Pool database role.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n                IF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'AppManagement_Application_Pool' AND type = 'R')\r\n                Begin\r\n                    DECLARE @RoleMemberName sysname\r\n                    DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                    select [name]\r\n                    from sys.database_principals \r\n                    where name <> 'dbo' and principal_id in ( \r\n                        select member_principal_id \r\n                        from sys.database_role_members \r\n                        where role_principal_id in (\r\n                            select principal_id\r\n                            FROM sys.database_principals where [name] = N'AppManagement_Application_Pool'  AND type = 'R' ))\r\n\r\n                    OPEN Member_Cursor;\r\n\r\n                    FETCH NEXT FROM Member_Cursor\r\n                    into @RoleMemberName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n\r\n                        exec sp_droprolemember @rolename=N'AppManagement_Application_Pool', @membername= @RoleMemberName\r\n\r\n                        FETCH NEXT FROM Member_Cursor\r\n                        into @RoleMemberName\r\n                    END;\r\n\r\n                    CLOSE Member_Cursor;\r\n                    DEALLOCATE Member_Cursor;\r\n\r\n                    DROP SCHEMA [AppManagement_Application_Pool]\r\n                    DROP ROLE [AppManagement_Application_Pool]\r\n                End\r\n                ");
		}

		// Token: 0x040192DF RID: 103135
		private const string EnsureChangesSql = "\r\n                IF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'AppManagement_Application_Pool' AND type = 'R')\r\n                Begin\r\n                    DECLARE @RoleMemberName sysname\r\n                    DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                    select [name]\r\n                    from sys.database_principals \r\n                    where name <> 'dbo' and principal_id in ( \r\n                        select member_principal_id \r\n                        from sys.database_role_members \r\n                        where role_principal_id in (\r\n                            select principal_id\r\n                            FROM sys.database_principals where [name] = N'AppManagement_Application_Pool'  AND type = 'R' ))\r\n\r\n                    OPEN Member_Cursor;\r\n\r\n                    FETCH NEXT FROM Member_Cursor\r\n                    into @RoleMemberName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n\r\n                        exec sp_droprolemember @rolename=N'AppManagement_Application_Pool', @membername= @RoleMemberName\r\n\r\n                        FETCH NEXT FROM Member_Cursor\r\n                        into @RoleMemberName\r\n                    END;\r\n\r\n                    CLOSE Member_Cursor;\r\n                    DEALLOCATE Member_Cursor;\r\n\r\n                    DROP SCHEMA [AppManagement_Application_Pool]\r\n                    DROP ROLE [AppManagement_Application_Pool]\r\n                End\r\n                ";
	}
}
