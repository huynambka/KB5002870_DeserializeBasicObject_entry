using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003330 RID: 13104
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDatabaseSequence : SPActionSequence, ISchemaVersioned, ICompatibleSchemaVersioned
	{
		// Token: 0x17009EC6 RID: 40646
		// (get) Token: 0x0601EC2E RID: 125998
		protected abstract string DatabaseConnectionString { get; }

		// Token: 0x17009EC7 RID: 40647
		// (get) Token: 0x0601EC2F RID: 125999 RVA: 0x00A97C20 File Offset: 0x00A95E20
		protected SPDatabase Database
		{
			get
			{
				if (this.m_db == null)
				{
					this.m_db = base.UpgradableObject as SPDatabase;
				}
				return this.m_db;
			}
		}

		// Token: 0x17009EC8 RID: 40648
		// (get) Token: 0x0601EC30 RID: 126000 RVA: 0x00A97C47 File Offset: 0x00A95E47
		internal string ConnectionString
		{
			get
			{
				return this.DatabaseConnectionString;
			}
		}

		// Token: 0x17009EC9 RID: 40649
		// (get) Token: 0x0601EC31 RID: 126001 RVA: 0x00A97C4F File Offset: 0x00A95E4F
		internal SqlSession SqlSession
		{
			get
			{
				return this.Database.SqlSession;
			}
		}

		// Token: 0x0601EC32 RID: 126002 RVA: 0x00A97C5C File Offset: 0x00A95E5C
		internal TransactionalSqlSession CreateTransactionalSession()
		{
			return TransactionalSqlSession.GetSession(this.DatabaseConnectionString);
		}

		// Token: 0x17009ECA RID: 40650
		// (get) Token: 0x0601EC33 RID: 126003 RVA: 0x00A97C6C File Offset: 0x00A95E6C
		public Version BackwardsCompatibleSchemaVersion
		{
			get
			{
				if (this.m_verCompatSchema == null)
				{
					this.m_verCompatSchema = (SPUtility.GetAttribute(base.GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), true) as BackwardsCompatibleSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
					if (this.m_verCompatSchema == null)
					{
						this.m_verCompatSchema = this.TargetSchemaVersion;
					}
				}
				return this.m_verCompatSchema;
			}
		}

		// Token: 0x17009ECB RID: 40651
		// (get) Token: 0x0601EC34 RID: 126004 RVA: 0x00A97CCD File Offset: 0x00A95ECD
		public Version TargetSchemaVersion
		{
			get
			{
				if (this.m_verSchema == null)
				{
					this.m_verSchema = (SPUtility.GetAttribute(base.GetType(), typeof(TargetSchemaVersionAttribute), true) as TargetSchemaVersionAttribute).TargetSchemaVersion;
				}
				return this.m_verSchema;
			}
		}

		// Token: 0x17009ECC RID: 40652
		// (get) Token: 0x0601EC35 RID: 126005 RVA: 0x00A97D0C File Offset: 0x00A95F0C
		// (set) Token: 0x0601EC36 RID: 126006 RVA: 0x00A97DE0 File Offset: 0x00A95FE0
		public Version SchemaVersion
		{
			get
			{
				if (this.Database.Status != SPObjectStatus.Online)
				{
					base.Log.DebugTag(2459591U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Calling get SchemaVersion on Database {0}, Status = {1}.", new object[]
					{
						this.Database.Name,
						this.Database.Status
					}));
				}
				Version version = this.GetVersion(base.Id, null);
				base.Log.DebugTag(2459592U, string.Format(CultureInfo.InvariantCulture, "Returning SchemaVersion [{0}] for Database {1}, Status = {2}.", new object[]
				{
					(version == null) ? "(null)" : version.ToString(),
					this.Database.Name,
					this.Database.Status
				}));
				return version;
			}
			set
			{
				if (this.Database.Status != SPObjectStatus.Online)
				{
					base.Log.DebugTag(2459593U, string.Format(CultureInfo.InvariantCulture, "Calling set SchemaVersion on Database {0}, Status = {1}, Value = {2}.", new object[]
					{
						this.Database.Name,
						this.Database.Status,
						(value == null) ? "null" : value.ToString()
					}));
				}
				this.SetVersion(base.Id, value);
			}
		}

		// Token: 0x17009ECD RID: 40653
		// (get) Token: 0x0601EC37 RID: 126007 RVA: 0x00A97E68 File Offset: 0x00A96068
		public override TriState IsBackwardsCompatible
		{
			get
			{
				bool flag = !(this.Database == null) && this.Database.AllowDatabaseWithHigherSchemaVersion;
				if (flag && this.SchemaVersion != null && this.SchemaVersion > this.TargetSchemaVersion)
				{
					if (base.Log.ShouldLog(LogLevel.Verbose))
					{
						base.Log.VerboseTag(4245522U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True, CurrentVersion = {1}, TargetSchemaVersion = {2}. SPDatabaseService.allowDatabaseWithHigherSchemaVersion = true", new object[]
						{
							this.Database.Name,
							this.SchemaVersion,
							this.TargetSchemaVersion
						}));
					}
					return TriState.True;
				}
				return base.IsBackwardsCompatible;
			}
		}

		// Token: 0x0601EC38 RID: 126008 RVA: 0x00A97F13 File Offset: 0x00A96113
		public override void Upgrade()
		{
			SPDatabaseSequence.fixDBCompatLevel(this.SqlSession, base.Log);
			base.Upgrade();
		}

		// Token: 0x0601EC39 RID: 126009 RVA: 0x00A97F2C File Offset: 0x00A9612C
		internal void DropAllTVFs(string schemaName)
		{
			string text = "\r\n                DECLARE c CURSOR STATIC FOR\r\n                    SELECT name\r\n                    FROM sys.objects WITH (NOLOCK)\r\n                    WHERE type IN ('IF', 'TF') and is_ms_shipped = 0\r\n                    AND schema_id = SCHEMA_ID('{0}')\r\n                    AND name NOT IN ({1})\r\n\r\n                DECLARE @_objname sysname, @_queryProcs NVARCHAR(max)\r\n                OPEN c\r\n                WHILE 1 = 1\r\n                BEGIN\r\n                    FETCH NEXT FROM c INTO @_objname\r\n                    IF @@FETCH_STATUS = -1\r\n                        BREAK\r\n                    IF @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        SET @_queryProcs = 'DROP FUNCTION [' +  @_objname + ']'\r\n                        EXEC sp_executesql @_queryProcs\r\n                    END\r\n                END\r\n                CLOSE c\r\n                DEALLOCATE c\r\n            ";
			string text2 = string.Empty;
			foreach (string text3 in this.NonModifiableFunctions)
			{
				if (text2.Length != 0)
				{
					text2 += ", ";
				}
				text2 = text2 + "N'" + text3 + "'";
			}
			base.Log.DebugTag(2459596U, string.Format(CultureInfo.InvariantCulture, "Dropping all TVF functions.", new object[0]));
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(this.SqlSession, null, string.Format(CultureInfo.InvariantCulture, text, new object[] { schemaName, text2 }), base.Log);
		}

		// Token: 0x0601EC3A RID: 126010 RVA: 0x00A97FE0 File Offset: 0x00A961E0
		internal void DropAllFNs(string schemaName)
		{
			string text = "\r\n                DECLARE c CURSOR STATIC FOR\r\n                    SELECT name\r\n                    FROM sys.objects WITH (NOLOCK)\r\n                    WHERE type = 'FN' AND is_ms_shipped = 0\r\n                    AND schema_id = SCHEMA_ID('{0}')\r\n                    AND name NOT IN ({1})\r\n\r\n                DECLARE @_objname sysname, @_queryProcs NVARCHAR(max)\r\n                OPEN c\r\n                WHILE 1 = 1\r\n                BEGIN\r\n                    FETCH NEXT FROM c INTO @_objname\r\n                    IF @@FETCH_STATUS = -1\r\n                        BREAK\r\n                    IF @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        SET @_queryProcs = 'DROP FUNCTION [' +  @_objname + ']'\r\n                        EXEC sp_executesql @_queryProcs\r\n                    END\r\n                END\r\n                CLOSE c\r\n                DEALLOCATE c\r\n            ";
			string text2 = string.Empty;
			foreach (string text3 in this.NonModifiableFunctions)
			{
				if (text2.Length != 0)
				{
					text2 += ", ";
				}
				text2 = text2 + "N'" + text3 + "'";
			}
			base.Log.DebugTag(2459597U, string.Format(CultureInfo.InvariantCulture, "Dropping all FN functions.", new object[0]));
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(this.SqlSession, null, string.Format(CultureInfo.InvariantCulture, text, new object[] { schemaName, text2 }), base.Log);
		}

		// Token: 0x0601EC3B RID: 126011 RVA: 0x00A98094 File Offset: 0x00A96294
		internal static void fixDBCompatLevel(SqlSession sqlsession, SPLog log)
		{
			if (!sqlsession.IsSqlAzure)
			{
				SPDatabaseSequence.ExecuteDataDefinitionMethodCore(sqlsession, null, string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sys.databases WHERE database_id = db_id() AND compatibility_level != {0})\r\n                BEGIN\r\n                    DECLARE @setlvl nvarchar(max)\r\n                    SET @setlvl = 'ALTER DATABASE ' + quotename(db_name()) + ' SET COMPATIBILITY_LEVEL = {0}'\r\n                    EXEC sp_executesql @setlvl\r\n                END", new object[] { 130 }), log);
				if (log != null)
				{
					log.DebugTag(3408343U, string.Format(CultureInfo.InvariantCulture, "Done setting the database compatibility level to {0}.", new object[] { 130 }));
					return;
				}
			}
			else
			{
				log.DebugTag(3408344U, string.Format(CultureInfo.InvariantCulture, "SQL Azure does not support ALTER DATABASE: not setting database COMPATABILITY_LEVEL", new object[0]));
			}
		}

		// Token: 0x0601EC3C RID: 126012 RVA: 0x00A98128 File Offset: 0x00A96328
		protected void DropRoleMemberOfDBOwner()
		{
			this.DropRoleMemberOfDBOwner("dbo");
		}

		// Token: 0x0601EC3D RID: 126013 RVA: 0x00A98135 File Offset: 0x00A96335
		internal void DropRoleMemberOfDBOwner(string schemaName)
		{
			SPDatabaseSequence.DropRoleMemberOfDBOwner(this.SqlSession, base.Log, schemaName);
		}

		// Token: 0x0601EC3E RID: 126014 RVA: 0x00A9814C File Offset: 0x00A9634C
		internal static void DropRoleMemberOfDBOwner(SqlSession sqlSession, SPLog log, string schemaName)
		{
			if (sqlSession.IsSqlAzure)
			{
				log.DebugTag(3446291U, string.Format(CultureInfo.InvariantCulture, "SQL Azure does not support sys.syslogins", new object[0]));
				return;
			}
			int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "BypassDboDropMember", 0);
			if (localMachineRegistryValue > 0)
			{
				log.DebugTag(22361117U, string.Format(CultureInfo.InvariantCulture, "Bypassing dopping of role members for DBO.", new object[0]));
				return;
			}
			string name = WindowsIdentity.GetCurrent().Name;
			string text = string.Concat(new string[] { "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'db_owner' AND type = 'R')\r\n                DECLARE @RoleMemberName sysname\r\n                BEGIN\r\n                    IF EXISTS (SELECT TOP 1 1 FROM sys.database_principals JOIN sys.syslogins ON sys.database_principals.sid = sys.syslogins.sid\r\n                                     WHERE sys.syslogins.name = N'", name, "')\r\n                    BEGIN\r\n                        DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT [name]\r\n                        FROM sys.database_principals \r\n                        WHERE name <> '{0}' \r\n                            AND name <> (SELECT TOP 1 sys.database_principals.name FROM sys.database_principals JOIN sys.syslogins ON sys.database_principals.sid = sys.syslogins.sid\r\n                                         WHERE sys.syslogins.name = N'", name, "') \r\n                            AND principal_id IN ( \r\n                            SELECT member_principal_id \r\n                            FROM sys.database_role_members \r\n                            WHERE role_principal_id IN (\r\n                                SELECT principal_id\r\n                                FROM sys.database_principals WHERE [name] = N'db_owner'  AND type = 'R' ))                        \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT [name]\r\n                        FROM sys.database_principals \r\n                        WHERE name <> '{0}' \r\n                            AND principal_id IN ( \r\n                            SELECT member_principal_id \r\n                            FROM sys.database_role_members \r\n                            WHERE role_principal_id IN (\r\n                                SELECT principal_id\r\n                                FROM sys.database_principals WHERE [name] = N'db_owner'  AND type = 'R' ))\r\n                    END\r\n\r\n                    OPEN Member_Cursor;\r\n\r\n                    FETCH NEXT FROM Member_Cursor\r\n                    into @RoleMemberName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n\r\n                        exec sp_droprolemember @rolename=N'db_owner', @membername= @RoleMemberName\r\n\r\n                        FETCH NEXT FROM Member_Cursor\r\n                        into @RoleMemberName\r\n                    END;\r\n\r\n                    CLOSE Member_Cursor;\r\n                    DEALLOCATE Member_Cursor;\r\n                END" });
			log.DebugTag(2459598U, string.Format(CultureInfo.InvariantCulture, "Dropping all SQL roles and rolemembers of db_owner.", new object[0]));
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(sqlSession, null, string.Format(CultureInfo.InvariantCulture, text, new object[] { schemaName }), log);
		}

		// Token: 0x0601EC3F RID: 126015 RVA: 0x00A9823D File Offset: 0x00A9643D
		protected void RevokeRolesPermissions()
		{
			this.RevokeRolesPermissions("dbo");
		}

		// Token: 0x0601EC40 RID: 126016 RVA: 0x00A9824C File Offset: 0x00A9644C
		internal void RevokeRolesPermissions(string schemaName)
		{
			string text = "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'SPReadOnly' AND type = 'R')\r\n                    Begin\r\n                    DECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n                    -- REVOKE SELECT permission from all sharepoint stored procedures and functions in SPReadOnly\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n                        FROM INFORMATION_SCHEMA.ROUTINES\r\n                        WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            -- Inline table-valued functions\r\n                            IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n                                SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- Revoke SELECT on all SharePoint tables\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT TABLE_NAME\r\n                        FROM INFORMATION_SCHEMA.TABLES\r\n                        WHERE TABLE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- Revoke EXECUTE on User-defined type\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT NAME\r\n                        FROM SYS.TYPES\r\n                        WHERE IS_USER_DEFINED = 1\r\n                        AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n                End\r\n                ";
			string text2 = "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'SPDataAccess' AND type = 'R')\r\n                    Begin\r\n                    DECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n                    -- REVOKE EXECUTE or SELECT on all SharePoint stored procedures and functions\r\n                    DECLARE @num int\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n                        FROM INFORMATION_SCHEMA.ROUTINES\r\n                        WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            -- Stored procedures\r\n                            IF (@objtype = 'PROCEDURE' OR (@objtype = 'FUNCTION' AND @datatype <> 'TABLE'))\r\n                                SET @query = 'REVOKE EXECUTE ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n\r\n                            -- REVOKE SELECT,DELETE AND UPDATE from every table-valued function\r\n                            DECLARE @revokePerms NVARCHAR(255)\r\n                            IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n                            BEGIN\r\n                                IF (OBJECTPROPERTY(object_id(@objName), 'IsInlineFunction') = 1)\r\n                                BEGIN\r\n                                    SET @revokePerms = N'DELETE, INSERT, REFERENCES, SELECT, UPDATE'\r\n                                END\r\n                                ELSE\r\n                                BEGIN\r\n                                    SET @revokePerms = N'REFERENCES, SELECT'\r\n                                END\r\n\r\n                                SET @query = 'REVOKE ' + @revokePerms + ' ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n                            END\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- REVOKE SELECT on all SharePoint tables\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT TABLE_NAME\r\n                        FROM INFORMATION_SCHEMA.TABLES\r\n                        WHERE TABLE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- REVOKE EXECUTE on User-defined type\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT NAME\r\n                        FROM SYS.TYPES\r\n                        WHERE IS_USER_DEFINED = 1\r\n                        AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n                End\r\n                ";
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(this.SqlSession, null, string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				schemaName,
				schemaName.ToUpper(CultureInfo.InvariantCulture)
			}), base.Log);
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(this.SqlSession, null, string.Format(CultureInfo.InvariantCulture, text2, new object[]
			{
				schemaName,
				schemaName.ToUpper(CultureInfo.InvariantCulture)
			}), base.Log);
		}

		// Token: 0x0601EC41 RID: 126017 RVA: 0x00A982D4 File Offset: 0x00A964D4
		internal static void EnsureVersionsTable(SqlSession sqlSession, ISqlSession isqlSession, SPLog log)
		{
			string text;
			if (sqlSession != null && sqlSession.IsSqlAzure)
			{
				text = "";
			}
			else
			{
				text = ",FILLFACTOR=95";
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Versions]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[Versions] (\r\n                [VersionId]                 uniqueidentifier NOT NULL,\r\n                [Version]                   nvarchar(64) NOT NULL,\r\n                [Id]                        int IDENTITY NOT NULL,\r\n                [UserName]                  nvarchar(255) NULL,\r\n                [TimeStamp]                 datetime NULL,\r\n                [FinalizeTimeStamp]         datetime NULL,\r\n                [Mode]                      int NULL,\r\n                [ModeStack]                 int NULL,\r\n                [Updates]                   int DEFAULT 0 NOT NULL,\r\n                [Notes]                     nvarchar(1024) NULL,\r\n                CONSTRAINT [Versions_PK]    PRIMARY KEY CLUSTERED (VersionId, Id)\r\n            )\r\n            END\r\n            ELSE IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id WHERE sysobjects.name='Versions' and syscolumns.name = 'TimeStamp')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[Versions] DROP Versions_PK\r\n                ALTER TABLE [dbo].[Versions] ADD\r\n                    Id        int IDENTITY NOT NULL,\r\n                    UserName  nvarchar(255) NULL,\r\n                    TimeStamp datetime NULL,\r\n                    FinalizeTimeStamp datetime NULL,\r\n                    Mode      int NULL,\r\n                    ModeStack int NULL,\r\n                    Updates   int DEFAULT 0 NOT NULL,\r\n                    Notes     nvarchar(1024) NULL,\r\n                    CONSTRAINT Versions_PK PRIMARY KEY CLUSTERED (VersionId, Id)\r\n            END\r\n            IF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='Versions_PK' AND object_id=object_id(N'[dbo].[Versions]'))\r\n               OR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='Versions_PK' AND object_id=object_id(N'[dbo].[Versions]')))\r\n            BEGIN\r\n                ALTER INDEX [Versions_PK] ON [dbo].[Versions] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n                    {0}\r\n                    )\r\n            END\r\n            ", new object[] { text });
			SPDatabaseSequence.ExecuteDataDefinitionMethodCore(sqlSession, isqlSession, text2, log);
		}

		// Token: 0x0601EC42 RID: 126018 RVA: 0x00A98320 File Offset: 0x00A96520
		internal static void ExecuteDataDefinitionMethodCore(SqlSession sqlSession, ISqlSession isqlSession, string sqlscript, SPLog log)
		{
			SqlCommand sqlCommand = null;
			if (log != null)
			{
				log.DebugTag(3408345U, string.Format(CultureInfo.InvariantCulture, "Executing SQL DDL Script.", new object[0]));
			}
			try
			{
				sqlCommand = SPSqlCommandFactory.Make(sqlscript);
				if (isqlSession != null)
				{
					isqlSession.ExecuteNonQuery(sqlCommand);
				}
				else
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (Exception ex)
			{
				if (log != null)
				{
					log.ErrorTag(3408346U, "Error running SQL DDL Script: {0}. {1}", new object[]
					{
						(sqlscript.Length < 100) ? sqlscript : (sqlscript.Substring(0, 100) + "..."),
						ex
					});
				}
				throw;
			}
			finally
			{
				if (sqlCommand != null)
				{
					sqlCommand.Dispose();
				}
			}
		}

		// Token: 0x0601EC43 RID: 126019 RVA: 0x00A983E0 File Offset: 0x00A965E0
		protected Version GetVersion(Guid id, Version defaultVersion)
		{
			return SPDatabaseSequence.GetVersion(this.Database, id, defaultVersion, this.SqlSession, this);
		}

		// Token: 0x17009ECE RID: 40654
		// (get) Token: 0x0601EC44 RID: 126020 RVA: 0x00A983F6 File Offset: 0x00A965F6
		protected static Version MinSupportedSchemaVersion
		{
			get
			{
				return SPConstant.MinSupportedSchemaVersion;
			}
		}

		// Token: 0x0601EC45 RID: 126021 RVA: 0x00A98400 File Offset: 0x00A96600
		internal static Version GetVersion(SPDatabase database, Guid id, Version defaultVersion, SqlSession session, SPDatabaseSequence sequence)
		{
			Version version = defaultVersion;
			if (database != null && database.VersionsCache.TryGetValue(id, out version))
			{
				if (sequence != null && sequence.Log.ShouldLog(LogLevel.Debug))
				{
					sequence.Log.DebugTag(21304153U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for Database [{0}] from cache with version Id {3}, Status = {1}.", new object[] { database.Name, database.Status, version, id }));
				}
				return version;
			}
			if (session == null)
			{
				string text = "Could not get a SqlSession to the default Database";
				if (sequence != null)
				{
					sequence.Log.ErrorTag(2459599U, text);
				}
				throw new SPDatabaseException(text);
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(SPSqlScript.GetVersion))
				{
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
					sqlParameter.Direction = ParameterDirection.Output;
					Dictionary<Guid, Version> dictionary = new Dictionary<Guid, Version>();
					using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
							{
								Guid guid = sqlDataReader.GetGuid(0);
								Version version2 = new Version(sqlDataReader.GetString(1));
								if (guid == id)
								{
									version = version2;
								}
								dictionary[guid] = version2;
							}
						}
					}
					if (database != null)
					{
						foreach (KeyValuePair<Guid, Version> keyValuePair in dictionary)
						{
							database.VersionsCache[keyValuePair.Key] = keyValuePair.Value;
						}
					}
					if (version == null && sequence != null)
					{
						sequence.Log.InfoTag(2459600U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Missing Version, Id = {0}.", new object[] { id }));
						if (defaultVersion != null)
						{
							sequence.Log.InfoTag(2459601U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Defaulting to Version = {0}, Id = {1}.", new object[] { defaultVersion, id }));
							try
							{
								sequence.SetVersion(id, defaultVersion);
							}
							catch (Exception ex)
							{
								sequence.Log.InfoTag(2459602U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Could not set version to [{0}] for version ID = {1}: {2}.", new object[] { defaultVersion, id, ex }));
							}
						}
					}
				}
			}
			if (sequence != null && sequence.Log.ShouldLog(LogLevel.Debug))
			{
				sequence.Log.DebugTag(2459605U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for Database [{0}] from database with version Id {3}, Status = {1}.", new object[] { database.Name, database.Status, version, id }));
			}
			return version;
		}

		// Token: 0x0601EC46 RID: 126022 RVA: 0x00A98780 File Offset: 0x00A96980
		protected void SetVersion(Guid id, Version version)
		{
			if (null == version)
			{
				base.Log.ErrorTag(2459603U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to null on Database [{0}] with version Id {2}, Status = {1}.", new object[]
				{
					this.Database.Name,
					this.Database.Status,
					id
				}));
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Version cannot be null", new object[0]));
			}
			ISqlSession sqlSession = null;
			SPDatabaseAction spdatabaseAction = base.RunningAction as SPDatabaseAction;
			if (spdatabaseAction != null && spdatabaseAction.SqlSession != null)
			{
				sqlSession = spdatabaseAction.SqlSession;
			}
			if (sqlSession == null)
			{
				Version version2 = this.GetVersion(id, null);
				if (version == version2)
				{
					if (base.Log.ShouldLog(LogLevel.Info))
					{
						base.Log.InfoTag(2459604U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} == {3} on Database [{0}] with version Id {4}, Status = {1} -- skipping.", new object[]
						{
							this.Database.Name,
							this.Database.Status,
							version,
							version2,
							id
						}));
					}
					return;
				}
				if (version2 != null && version < version2)
				{
					if (base.Log.ShouldLog(LogLevel.Info))
					{
						base.Log.InfoTag(21304154U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} < {3} on Database [{0}] with version Id {4}, Status = {1} -- skipping.", new object[]
						{
							this.Database.Name,
							this.Database.Status,
							version,
							version2,
							id
						}));
					}
					return;
				}
				if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(21304155U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} from {3} on Database [{0}] with version Id {4}, Status = {1}.", new object[]
					{
						this.Database.Name,
						this.Database.Status,
						version,
						version2,
						id
					}));
				}
			}
			SPDatabaseSequence.EnsureVersionsTable(this.SqlSession, sqlSession, base.Log);
			string setVersion = SPSqlScript.SetVersion;
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(setVersion))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				sqlParameter.Value = version.ToString();
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = id;
				sqlCommand.Parameters.AddWithValue("@UserName", Environment.UserDomainName + "\\" + Environment.UserName);
				sqlCommand.Parameters.AddWithValue("@Mode", base.Session.Mode);
				sqlCommand.Parameters.AddWithValue("@ModeStack", base.Session.Mode);
				sqlCommand.Parameters.AddWithValue("@Notes", string.Empty);
				sqlCommand.Parameters.AddWithValue("@Finalize", false);
				if (sqlSession != null)
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				else
				{
					this.SqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			if (this.Database != null)
			{
				this.Database.VersionsCache[id] = version;
			}
		}

		// Token: 0x17009ECF RID: 40655
		// (get) Token: 0x0601EC47 RID: 126023 RVA: 0x00A98AF8 File Offset: 0x00A96CF8
		internal virtual SqlSchema BaseSqlSchema
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009ED0 RID: 40656
		// (get) Token: 0x0601EC48 RID: 126024 RVA: 0x00A98AFB File Offset: 0x00A96CFB
		internal virtual SqlSchema UpgradedSqlSchema
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009ED1 RID: 40657
		// (get) Token: 0x0601EC49 RID: 126025 RVA: 0x00A98AFE File Offset: 0x00A96CFE
		internal virtual string[] NonModifiableFunctions
		{
			get
			{
				return SPStoredProcedureVerifier.DefaultNonModifiableFunctions;
			}
		}

		// Token: 0x17009ED2 RID: 40658
		// (get) Token: 0x0601EC4A RID: 126026 RVA: 0x00A98B08 File Offset: 0x00A96D08
		internal SqlSchema CurrentSqlSchema
		{
			get
			{
				if (this.m_sqlSchema == null)
				{
					this.m_sqlSchema = this.BaseSqlSchema;
					if (this.m_sqlSchema == null)
					{
						return null;
					}
					Version schemaVersion = this.SchemaVersion;
					foreach (KeyValuePair<Version, SPAction> keyValuePair in base.Actions)
					{
						Version key = keyValuePair.Key;
						ISchemaUpgradeAction schemaUpgradeAction = keyValuePair.Value as ISchemaUpgradeAction;
						if (schemaUpgradeAction != null && key <= schemaVersion)
						{
							schemaUpgradeAction.UpdateSchema(this.m_sqlSchema, null);
						}
					}
				}
				return this.m_sqlSchema;
			}
		}

		// Token: 0x040193D9 RID: 103385
		private SPDatabase m_db;

		// Token: 0x040193DA RID: 103386
		private Version m_verSchema;

		// Token: 0x040193DB RID: 103387
		private Version m_verCompatSchema;

		// Token: 0x040193DC RID: 103388
		private SqlSchema m_sqlSchema;
	}
}
