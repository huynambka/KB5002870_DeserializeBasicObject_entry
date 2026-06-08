using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003878 RID: 14456
	internal sealed class BdcDatabaseRoleManager
	{
		// Token: 0x060216F2 RID: 136946 RVA: 0x00BA1DD8 File Offset: 0x00B9FFD8
		public static void AddBdcRolesToDatabase(SqlSession session, bool isForMinDb = false)
		{
			BdcDatabaseRoleManager bdcDatabaseRoleManager = new BdcDatabaseRoleManager(session, isForMinDb);
			bdcDatabaseRoleManager.ClearRole("SPDataAccess");
			List<SQLSecurable> list = new List<SQLSecurable>();
			SQLSecurable sqlsecurable = new SQLSecurable(SQLSecurable.SecurableType.StoredProcedure, SQLSecurable.SecurablePermissions.EXECUTE);
			list.Add(sqlsecurable);
			SQLSecurable sqlsecurable2 = new SQLSecurable(SQLSecurable.SecurableType.ScalarValuedFunction, SQLSecurable.SecurablePermissions.EXECUTE);
			list.Add(sqlsecurable2);
			SQLSecurable sqlsecurable3 = new SQLSecurable(SQLSecurable.SecurableType.InlineTableValuedFunction, (SQLSecurable.SecurablePermissions)5);
			list.Add(sqlsecurable3);
			SQLSecurable sqlsecurable4 = new SQLSecurable(SQLSecurable.SecurableType.MultilineTableValuedFunction, SQLSecurable.SecurablePermissions.SELECT);
			list.Add(sqlsecurable4);
			SQLSecurable sqlsecurable5 = new SQLSecurable(SQLSecurable.SecurableType.Table, (SQLSecurable.SecurablePermissions)15);
			list.Add(sqlsecurable5);
			SQLSecurable sqlsecurable6 = new SQLSecurable(SQLSecurable.SecurableType.UserDefinedType, SQLSecurable.SecurablePermissions.EXECUTE);
			list.Add(sqlsecurable6);
			bdcDatabaseRoleManager.AddRole("SPDataAccess", list);
		}

		// Token: 0x060216F3 RID: 136947 RVA: 0x00BA1E70 File Offset: 0x00BA0070
		public static void RemoveBdcRoleFromDatabase(SqlSession session, string roleName)
		{
			BdcDatabaseRoleManager bdcDatabaseRoleManager = new BdcDatabaseRoleManager(session, false);
			bdcDatabaseRoleManager.ClearRole(roleName);
		}

		// Token: 0x060216F4 RID: 136948 RVA: 0x00BA1E8C File Offset: 0x00BA008C
		public BdcDatabaseRoleManager(SqlSession sqlSession, bool isForMinDb = false)
		{
			this.sqlSession = sqlSession;
			this.commandTimeout = 0;
			this.isForMinDb = isForMinDb;
		}

		// Token: 0x060216F5 RID: 136949 RVA: 0x00BA1EAC File Offset: 0x00BA00AC
		public void AddRole(string roleName, List<SQLSecurable> securables)
		{
			if (!this.isForMinDb)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\r\n-- Drop existing role members\r\nIF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R')\r\nBegin\r\n    DECLARE @RoleMemberName sysname\r\n    DECLARE Member_Cursor CURSOR FOR\r\n    SELECT [name]\r\n    FROM sys.database_principals \r\n    WHERE\r\n        principal_id IN\r\n        ( \r\n            SELECT member_principal_id \r\n            from sys.database_role_members \r\n            where role_principal_id in (\r\n            select principal_id\r\n            FROM sys.database_principals where [name] = N'{0}'  AND type = 'R' ))\r\n\r\n    OPEN Member_Cursor;\r\n\r\n    FETCH NEXT FROM Member_Cursor\r\n    into @RoleMemberName\r\n\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n\r\n        exec sp_droprolemember @rolename=N'{0}', @membername= @RoleMemberName\r\n\r\n        FETCH NEXT FROM Member_Cursor\r\n        into @RoleMemberName\r\n    END;\r\n\r\n    CLOSE Member_Cursor;\r\n    DEALLOCATE Member_Cursor;\r\nEnd\r\n\r\n-- Drop/Create role\r\nIF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R')\r\nDROP ROLE [{0}]\r\nCREATE ROLE [{0}]\r\n", new object[] { roleName });
				StringReader stringReader = new StringReader(text);
				this.sqlSession.ExecuteScript(stringReader, this.commandTimeout);
			}
			foreach (SQLSecurable sqlsecurable in securables)
			{
				this.AddPermissionsToRole(roleName, sqlsecurable);
			}
		}

		// Token: 0x060216F6 RID: 136950 RVA: 0x00BA1F3C File Offset: 0x00BA013C
		public void ClearRole(string roleName)
		{
			if (this.isForMinDb)
			{
				ULS.SendTraceTag(6845508U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Ignore clearing role " + roleName + " in MinDB.");
				return;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "\r\nIF EXISTS\r\n(\r\n    SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R'\r\n)\r\nBEGIN\r\n    DECLARE @RoleMemberName sysname\r\n\r\n    DECLARE Member_Cursor CURSOR FOR\r\n    SELECT [name]\r\n    FROM sys.database_principals \r\n    WHERE principal_id IN\r\n    (\r\n        SELECT member_principal_id \r\n        FROM sys.database_role_members \r\n        WHERE role_principal_id IN\r\n        (\r\n            SELECT principal_id\r\n            FROM sys.database_principals\r\n            WHERE [name] = N'{0}' AND type = 'R'\r\n        )\r\n    )\r\n\r\n    OPEN Member_Cursor;\r\n    FETCH NEXT FROM Member_Cursor INTO @RoleMemberName\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n        exec sp_droprolemember @rolename=N'{0}', @membername= @RoleMemberName\r\n\r\n        FETCH NEXT FROM Member_Cursor INTO @RoleMemberName\r\n    END;\r\n\r\n    CLOSE Member_Cursor;\r\n    DEALLOCATE Member_Cursor;\r\nEND\r\n\r\nIF EXISTS\r\n(\r\n    SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R'\r\n)\r\nDROP ROLE [{0}]\r\n", new object[] { roleName });
			StringReader stringReader = new StringReader(text);
			this.sqlSession.ExecuteScript(stringReader, this.commandTimeout);
		}

		// Token: 0x060216F7 RID: 136951 RVA: 0x00BA1FA8 File Offset: 0x00BA01A8
		private void AddPermissionsToRole(string roleName, SQLSecurable securable)
		{
			string permissionsAsString = this.GetPermissionsAsString(securable.Permissions);
			if (string.IsNullOrEmpty(permissionsAsString))
			{
				return;
			}
			string text = string.Empty;
			switch (securable.Type)
			{
			case SQLSecurable.SecurableType.StoredProcedure:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        IF (@objtype = 'PROCEDURE')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n";
				break;
			case SQLSecurable.SecurableType.ScalarValuedFunction:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        IF (@objtype = 'FUNCTION' AND @datatype <> 'TABLE')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n";
				break;
			case SQLSecurable.SecurableType.InlineTableValuedFunction:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Grant permissions on inline TVFs\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE' AND @objname LIKE 'TVF_%')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        \r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";
				break;
			case SQLSecurable.SecurableType.MultilineTableValuedFunction:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Grant permissions on inline TVFs\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE' AND @objname NOT LIKE 'TVF_%')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        \r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";
				break;
			case SQLSecurable.SecurableType.Table:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{2}'\r\n    AND TABLE_TYPE='BASE TABLE'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";
				break;
			case SQLSecurable.SecurableType.UserDefinedType:
				text = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT t.NAME\r\n    FROM sys.types t\r\n    INNER JOIN sys.schemas s ON t.schema_id = s.schema_id\r\n      AND s.name = '{2}'\r\n      AND t.IS_USER_DEFINED = 1\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT {0} ON TYPE::[{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";
				break;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				permissionsAsString,
				roleName,
				this.isForMinDb ? "bcs" : "dbo"
			});
			StringReader stringReader = new StringReader(text2);
			this.sqlSession.ExecuteScript(stringReader, this.commandTimeout);
		}

		// Token: 0x060216F8 RID: 136952 RVA: 0x00BA207C File Offset: 0x00BA027C
		private string GetPermissionsAsString(SQLSecurable.SecurablePermissions permissions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if ((permissions & SQLSecurable.SecurablePermissions.SELECT) != SQLSecurable.SecurablePermissions.NONE)
			{
				stringBuilder.Append("SELECT");
			}
			if ((permissions & SQLSecurable.SecurablePermissions.INSERT) != SQLSecurable.SecurablePermissions.NONE)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("INSERT");
			}
			if ((permissions & SQLSecurable.SecurablePermissions.UPDATE) != SQLSecurable.SecurablePermissions.NONE)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("UPDATE");
			}
			if ((permissions & SQLSecurable.SecurablePermissions.DELETE) != SQLSecurable.SecurablePermissions.NONE)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("DELETE");
			}
			if ((permissions & SQLSecurable.SecurablePermissions.EXECUTE) != SQLSecurable.SecurablePermissions.NONE)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("EXECUTE");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0401B00E RID: 110606
		private const int DefaultCommandTimeout = 0;

		// Token: 0x0401B00F RID: 110607
		private bool isForMinDb;

		// Token: 0x0401B010 RID: 110608
		private SqlSession sqlSession;

		// Token: 0x0401B011 RID: 110609
		private int commandTimeout;

		// Token: 0x02003879 RID: 14457
		public static class RoleNames
		{
			// Token: 0x0401B012 RID: 110610
			public const string DBOwner = "db_owner";

			// Token: 0x0401B013 RID: 110611
			public const string SPDataAccessRole = "SPDataAccess";
		}

		// Token: 0x0200387A RID: 14458
		private static class Scripts
		{
			// Token: 0x0401B014 RID: 110612
			public const string Format_AddRoleScript_RoleName = "\r\n-- Drop existing role members\r\nIF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R')\r\nBegin\r\n    DECLARE @RoleMemberName sysname\r\n    DECLARE Member_Cursor CURSOR FOR\r\n    SELECT [name]\r\n    FROM sys.database_principals \r\n    WHERE\r\n        principal_id IN\r\n        ( \r\n            SELECT member_principal_id \r\n            from sys.database_role_members \r\n            where role_principal_id in (\r\n            select principal_id\r\n            FROM sys.database_principals where [name] = N'{0}'  AND type = 'R' ))\r\n\r\n    OPEN Member_Cursor;\r\n\r\n    FETCH NEXT FROM Member_Cursor\r\n    into @RoleMemberName\r\n\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n\r\n        exec sp_droprolemember @rolename=N'{0}', @membername= @RoleMemberName\r\n\r\n        FETCH NEXT FROM Member_Cursor\r\n        into @RoleMemberName\r\n    END;\r\n\r\n    CLOSE Member_Cursor;\r\n    DEALLOCATE Member_Cursor;\r\nEnd\r\n\r\n-- Drop/Create role\r\nIF  EXISTS (SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R')\r\nDROP ROLE [{0}]\r\nCREATE ROLE [{0}]\r\n";

			// Token: 0x0401B015 RID: 110613
			public const string Format_SetSprocPermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        IF (@objtype = 'PROCEDURE')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n";

			// Token: 0x0401B016 RID: 110614
			public const string Format_SetScalarFunctionPermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        IF (@objtype = 'FUNCTION' AND @datatype <> 'TABLE')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c\r\n";

			// Token: 0x0401B017 RID: 110615
			public const string Format_SetInlineTVFPermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Grant permissions on inline TVFs\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE' AND @objname LIKE 'TVF_%')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        \r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

			// Token: 0x0401B018 RID: 110616
			public const string Format_SetMultilineTVFPermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n    FROM INFORMATION_SCHEMA.ROUTINES\r\n    WHERE ROUTINE_SCHEMA = '{2}'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        -- Grant permissions on inline TVFs\r\n        IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE' AND @objname NOT LIKE 'TVF_%')\r\n            SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        \r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

			// Token: 0x0401B019 RID: 110617
			public const string Format_SetTablePermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT TABLE_NAME\r\n    FROM INFORMATION_SCHEMA.TABLES\r\n    WHERE TABLE_SCHEMA = '{2}'\r\n    AND TABLE_TYPE='BASE TABLE'\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT {0} ON [{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

			// Token: 0x0401B01A RID: 110618
			public const string Format_SetUDTPermissionsScript_Permissions_RoleName_Schema = "\r\n\r\nDECLARE @objname sysname\r\nDECLARE @objtype NVARCHAR(max)\r\nDECLARE @datatype NVARCHAR(max)\r\nDECLARE @query NVARCHAR(max)\r\n\r\nDECLARE @num int\r\nDECLARE c CURSOR STATIC FOR\r\n    SELECT t.NAME\r\n    FROM sys.types t\r\n    INNER JOIN sys.schemas s ON t.schema_id = s.schema_id\r\n      AND s.name = '{2}'\r\n      AND t.IS_USER_DEFINED = 1\r\n\r\nOPEN c\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM c INTO @objname\r\n    IF @@FETCH_STATUS = -1\r\n        BREAK\r\n    IF @@FETCH_STATUS = 0\r\n    BEGIN\r\n        SET @query = 'GRANT {0} ON TYPE::[{2}].[' + @objname + '] TO [{1}]'\r\n        EXEC sp_executesql @query\r\n    END\r\nEND\r\nCLOSE c\r\nDEALLOCATE c";

			// Token: 0x0401B01B RID: 110619
			public const string Format_DropAllUsersAndRoleScript_RoleName = "\r\nIF EXISTS\r\n(\r\n    SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R'\r\n)\r\nBEGIN\r\n    DECLARE @RoleMemberName sysname\r\n\r\n    DECLARE Member_Cursor CURSOR FOR\r\n    SELECT [name]\r\n    FROM sys.database_principals \r\n    WHERE principal_id IN\r\n    (\r\n        SELECT member_principal_id \r\n        FROM sys.database_role_members \r\n        WHERE role_principal_id IN\r\n        (\r\n            SELECT principal_id\r\n            FROM sys.database_principals\r\n            WHERE [name] = N'{0}' AND type = 'R'\r\n        )\r\n    )\r\n\r\n    OPEN Member_Cursor;\r\n    FETCH NEXT FROM Member_Cursor INTO @RoleMemberName\r\n    WHILE @@FETCH_STATUS = 0\r\n    BEGIN\r\n        exec sp_droprolemember @rolename=N'{0}', @membername= @RoleMemberName\r\n\r\n        FETCH NEXT FROM Member_Cursor INTO @RoleMemberName\r\n    END;\r\n\r\n    CLOSE Member_Cursor;\r\n    DEALLOCATE Member_Cursor;\r\nEND\r\n\r\nIF EXISTS\r\n(\r\n    SELECT * FROM sys.database_principals WHERE name = N'{0}' AND type = 'R'\r\n)\r\nDROP ROLE [{0}]\r\n";
		}
	}
}
