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

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDatabaseSequence : SPActionSequence, ISchemaVersioned, ICompatibleSchemaVersioned
{
	private SPDatabase m_db;

	private Version m_verSchema;

	private Version m_verCompatSchema;

	private SqlSchema m_sqlSchema;

	protected abstract string DatabaseConnectionString { get; }

	protected SPDatabase Database
	{
		get
		{
			if (m_db == null)
			{
				m_db = base.UpgradableObject as SPDatabase;
			}
			return m_db;
		}
	}

	internal string ConnectionString => DatabaseConnectionString;

	internal SqlSession SqlSession => Database.SqlSession;

	public Version BackwardsCompatibleSchemaVersion
	{
		get
		{
			if (m_verCompatSchema == null)
			{
				m_verCompatSchema = (SPUtility.GetAttribute(GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), bRequired: true) as BackwardsCompatibleSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
				if (m_verCompatSchema == null)
				{
					m_verCompatSchema = TargetSchemaVersion;
				}
			}
			return m_verCompatSchema;
		}
	}

	public Version TargetSchemaVersion
	{
		get
		{
			if (m_verSchema == null)
			{
				m_verSchema = (SPUtility.GetAttribute(GetType(), typeof(TargetSchemaVersionAttribute), bRequired: true) as TargetSchemaVersionAttribute).TargetSchemaVersion;
			}
			return m_verSchema;
		}
	}

	public Version SchemaVersion
	{
		get
		{
			if (Database.Status != SPObjectStatus.Online)
			{
				base.Log.DebugTag(2459591u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Calling get SchemaVersion on Database {0}, Status = {1}.", new object[2] { Database.Name, Database.Status }));
			}
			Version version = GetVersion(base.Id, null);
			base.Log.DebugTag(2459592u, string.Format(CultureInfo.InvariantCulture, "Returning SchemaVersion [{0}] for Database {1}, Status = {2}.", new object[3]
			{
				(version == null) ? "(null)" : version.ToString(),
				Database.Name,
				Database.Status
			}));
			return version;
		}
		set
		{
			if (Database.Status != SPObjectStatus.Online)
			{
				base.Log.DebugTag(2459593u, string.Format(CultureInfo.InvariantCulture, "Calling set SchemaVersion on Database {0}, Status = {1}, Value = {2}.", new object[3]
				{
					Database.Name,
					Database.Status,
					(value == null) ? "null" : value.ToString()
				}));
			}
			SetVersion(base.Id, value);
		}
	}

	public override TriState IsBackwardsCompatible
	{
		get
		{
			if (!(Database == null) && Database.AllowDatabaseWithHigherSchemaVersion && SchemaVersion != null && SchemaVersion > TargetSchemaVersion)
			{
				if (base.Log.ShouldLog(LogLevel.Verbose))
				{
					base.Log.VerboseTag(4245522u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True, CurrentVersion = {1}, TargetSchemaVersion = {2}. SPDatabaseService.allowDatabaseWithHigherSchemaVersion = true", new object[3] { Database.Name, SchemaVersion, TargetSchemaVersion }));
				}
				return TriState.True;
			}
			return base.IsBackwardsCompatible;
		}
	}

	protected static Version MinSupportedSchemaVersion => SPConstant.MinSupportedSchemaVersion;

	internal virtual SqlSchema BaseSqlSchema => null;

	internal virtual SqlSchema UpgradedSqlSchema => null;

	internal virtual string[] NonModifiableFunctions => SPStoredProcedureVerifier.DefaultNonModifiableFunctions;

	internal SqlSchema CurrentSqlSchema
	{
		get
		{
			if (m_sqlSchema == null)
			{
				m_sqlSchema = BaseSqlSchema;
				if (m_sqlSchema == null)
				{
					return null;
				}
				Version schemaVersion = SchemaVersion;
				foreach (KeyValuePair<Version, SPAction> action in base.Actions)
				{
					Version key = action.Key;
					if (action.Value is ISchemaUpgradeAction schemaUpgradeAction && key <= schemaVersion)
					{
						schemaUpgradeAction.UpdateSchema(m_sqlSchema, null);
					}
				}
			}
			return m_sqlSchema;
		}
	}

	internal TransactionalSqlSession CreateTransactionalSession()
	{
		return TransactionalSqlSession.GetSession(DatabaseConnectionString);
	}

	public override void Upgrade()
	{
		fixDBCompatLevel(SqlSession, base.Log);
		base.Upgrade();
	}

	internal void DropAllTVFs(string schemaName)
	{
		string format = "\r\n                DECLARE c CURSOR STATIC FOR\r\n                    SELECT name\r\n                    FROM sys.objects WITH (NOLOCK)\r\n                    WHERE type IN ('IF', 'TF') and is_ms_shipped = 0\r\n                    AND schema_id = SCHEMA_ID('{0}')\r\n                    AND name NOT IN ({1})\r\n\r\n                DECLARE @_objname sysname, @_queryProcs NVARCHAR(max)\r\n                OPEN c\r\n                WHILE 1 = 1\r\n                BEGIN\r\n                    FETCH NEXT FROM c INTO @_objname\r\n                    IF @@FETCH_STATUS = -1\r\n                        BREAK\r\n                    IF @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        SET @_queryProcs = 'DROP FUNCTION [' +  @_objname + ']'\r\n                        EXEC sp_executesql @_queryProcs\r\n                    END\r\n                END\r\n                CLOSE c\r\n                DEALLOCATE c\r\n            ";
		string text = string.Empty;
		string[] nonModifiableFunctions = NonModifiableFunctions;
		foreach (string text2 in nonModifiableFunctions)
		{
			if (text.Length != 0)
			{
				text += ", ";
			}
			text = text + "N'" + text2 + "'";
		}
		base.Log.DebugTag(2459596u, string.Format(CultureInfo.InvariantCulture, "Dropping all TVF functions."));
		ExecuteDataDefinitionMethodCore(SqlSession, null, string.Format(CultureInfo.InvariantCulture, format, new object[2] { schemaName, text }), base.Log);
	}

	internal void DropAllFNs(string schemaName)
	{
		string format = "\r\n                DECLARE c CURSOR STATIC FOR\r\n                    SELECT name\r\n                    FROM sys.objects WITH (NOLOCK)\r\n                    WHERE type = 'FN' AND is_ms_shipped = 0\r\n                    AND schema_id = SCHEMA_ID('{0}')\r\n                    AND name NOT IN ({1})\r\n\r\n                DECLARE @_objname sysname, @_queryProcs NVARCHAR(max)\r\n                OPEN c\r\n                WHILE 1 = 1\r\n                BEGIN\r\n                    FETCH NEXT FROM c INTO @_objname\r\n                    IF @@FETCH_STATUS = -1\r\n                        BREAK\r\n                    IF @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        SET @_queryProcs = 'DROP FUNCTION [' +  @_objname + ']'\r\n                        EXEC sp_executesql @_queryProcs\r\n                    END\r\n                END\r\n                CLOSE c\r\n                DEALLOCATE c\r\n            ";
		string text = string.Empty;
		string[] nonModifiableFunctions = NonModifiableFunctions;
		foreach (string text2 in nonModifiableFunctions)
		{
			if (text.Length != 0)
			{
				text += ", ";
			}
			text = text + "N'" + text2 + "'";
		}
		base.Log.DebugTag(2459597u, string.Format(CultureInfo.InvariantCulture, "Dropping all FN functions."));
		ExecuteDataDefinitionMethodCore(SqlSession, null, string.Format(CultureInfo.InvariantCulture, format, new object[2] { schemaName, text }), base.Log);
	}

	internal static void fixDBCompatLevel(SqlSession sqlsession, SPLog log)
	{
		if (!sqlsession.IsSqlAzure)
		{
			ExecuteDataDefinitionMethodCore(sqlsession, null, string.Format(CultureInfo.InvariantCulture, "\r\n                IF EXISTS (SELECT * FROM sys.databases WHERE database_id = db_id() AND compatibility_level != {0})\r\n                BEGIN\r\n                    DECLARE @setlvl nvarchar(max)\r\n                    SET @setlvl = 'ALTER DATABASE ' + quotename(db_name()) + ' SET COMPATIBILITY_LEVEL = {0}'\r\n                    EXEC sp_executesql @setlvl\r\n                END", new object[1] { 130 }), log);
			log?.DebugTag(3408343u, string.Format(CultureInfo.InvariantCulture, "Done setting the database compatibility level to {0}.", new object[1] { 130 }));
		}
		else
		{
			log.DebugTag(3408344u, string.Format(CultureInfo.InvariantCulture, "SQL Azure does not support ALTER DATABASE: not setting database COMPATABILITY_LEVEL"));
		}
	}

	protected void DropRoleMemberOfDBOwner()
	{
		DropRoleMemberOfDBOwner("dbo");
	}

	internal void DropRoleMemberOfDBOwner(string schemaName)
	{
		DropRoleMemberOfDBOwner(SqlSession, base.Log, schemaName);
	}

	internal static void DropRoleMemberOfDBOwner(SqlSession sqlSession, SPLog log, string schemaName)
	{
		if (sqlSession.IsSqlAzure)
		{
			log.DebugTag(3446291u, string.Format(CultureInfo.InvariantCulture, "SQL Azure does not support sys.syslogins"));
			return;
		}
		int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "BypassDboDropMember", 0);
		if (localMachineRegistryValue > 0)
		{
			log.DebugTag(22361117u, string.Format(CultureInfo.InvariantCulture, "Bypassing dopping of role members for DBO."));
			return;
		}
		string name = WindowsIdentity.GetCurrent().Name;
		string format = "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'db_owner' AND type = 'R')\r\n                DECLARE @RoleMemberName sysname\r\n                BEGIN\r\n                    IF EXISTS (SELECT TOP 1 1 FROM sys.database_principals JOIN sys.syslogins ON sys.database_principals.sid = sys.syslogins.sid\r\n                                     WHERE sys.syslogins.name = N'" + name + "')\r\n                    BEGIN\r\n                        DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT [name]\r\n                        FROM sys.database_principals \r\n                        WHERE name <> '{0}' \r\n                            AND name <> (SELECT TOP 1 sys.database_principals.name FROM sys.database_principals JOIN sys.syslogins ON sys.database_principals.sid = sys.syslogins.sid\r\n                                         WHERE sys.syslogins.name = N'" + name + "') \r\n                            AND principal_id IN ( \r\n                            SELECT member_principal_id \r\n                            FROM sys.database_role_members \r\n                            WHERE role_principal_id IN (\r\n                                SELECT principal_id\r\n                                FROM sys.database_principals WHERE [name] = N'db_owner'  AND type = 'R' ))                        \r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT [name]\r\n                        FROM sys.database_principals \r\n                        WHERE name <> '{0}' \r\n                            AND principal_id IN ( \r\n                            SELECT member_principal_id \r\n                            FROM sys.database_role_members \r\n                            WHERE role_principal_id IN (\r\n                                SELECT principal_id\r\n                                FROM sys.database_principals WHERE [name] = N'db_owner'  AND type = 'R' ))\r\n                    END\r\n\r\n                    OPEN Member_Cursor;\r\n\r\n                    FETCH NEXT FROM Member_Cursor\r\n                    into @RoleMemberName\r\n\r\n                    WHILE @@FETCH_STATUS = 0\r\n                    BEGIN\r\n\r\n                        exec sp_droprolemember @rolename=N'db_owner', @membername= @RoleMemberName\r\n\r\n                        FETCH NEXT FROM Member_Cursor\r\n                        into @RoleMemberName\r\n                    END;\r\n\r\n                    CLOSE Member_Cursor;\r\n                    DEALLOCATE Member_Cursor;\r\n                END";
		log.DebugTag(2459598u, string.Format(CultureInfo.InvariantCulture, "Dropping all SQL roles and rolemembers of db_owner."));
		ExecuteDataDefinitionMethodCore(sqlSession, null, string.Format(CultureInfo.InvariantCulture, format, new object[1] { schemaName }), log);
	}

	protected void RevokeRolesPermissions()
	{
		RevokeRolesPermissions("dbo");
	}

	internal void RevokeRolesPermissions(string schemaName)
	{
		string format = "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'SPReadOnly' AND type = 'R')\r\n                    Begin\r\n                    DECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n                    -- REVOKE SELECT permission from all sharepoint stored procedures and functions in SPReadOnly\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n                        FROM INFORMATION_SCHEMA.ROUTINES\r\n                        WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            -- Inline table-valued functions\r\n                            IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n                                SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- Revoke SELECT on all SharePoint tables\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT TABLE_NAME\r\n                        FROM INFORMATION_SCHEMA.TABLES\r\n                        WHERE TABLE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- Revoke EXECUTE on User-defined type\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT NAME\r\n                        FROM SYS.TYPES\r\n                        WHERE IS_USER_DEFINED = 1\r\n                        AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' FROM SPReadOnly'\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n                End\r\n                ";
		string format2 = "\r\n                IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'SPDataAccess' AND type = 'R')\r\n                    Begin\r\n                    DECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n\r\n                    -- REVOKE EXECUTE or SELECT on all SharePoint stored procedures and functions\r\n                    DECLARE @num int\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT ROUTINE_NAME, ROUTINE_TYPE, DATA_TYPE\r\n                        FROM INFORMATION_SCHEMA.ROUTINES\r\n                        WHERE ROUTINE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname, @objtype, @datatype\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            -- Stored procedures\r\n                            IF (@objtype = 'PROCEDURE' OR (@objtype = 'FUNCTION' AND @datatype <> 'TABLE'))\r\n                                SET @query = 'REVOKE EXECUTE ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n\r\n                            -- REVOKE SELECT,DELETE AND UPDATE from every table-valued function\r\n                            DECLARE @revokePerms NVARCHAR(255)\r\n                            IF (@objtype = 'FUNCTION' AND @datatype = 'TABLE')\r\n                            BEGIN\r\n                                IF (OBJECTPROPERTY(object_id(@objName), 'IsInlineFunction') = 1)\r\n                                BEGIN\r\n                                    SET @revokePerms = N'DELETE, INSERT, REFERENCES, SELECT, UPDATE'\r\n                                END\r\n                                ELSE\r\n                                BEGIN\r\n                                    SET @revokePerms = N'REFERENCES, SELECT'\r\n                                END\r\n\r\n                                SET @query = 'REVOKE ' + @revokePerms + ' ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n                            END\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- REVOKE SELECT on all SharePoint tables\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT TABLE_NAME\r\n                        FROM INFORMATION_SCHEMA.TABLES\r\n                        WHERE TABLE_SCHEMA = '{1}'\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE SELECT ON [{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n\r\n                    -- REVOKE EXECUTE on User-defined type\r\n                    DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                        SELECT NAME\r\n                        FROM SYS.TYPES\r\n                        WHERE IS_USER_DEFINED = 1\r\n                        AND SCHEMA_ID = schema_id(N'{0}')\r\n\r\n                    OPEN c\r\n                    WHILE 1 = 1\r\n                    BEGIN\r\n                        FETCH NEXT FROM c INTO @objname\r\n                        IF @@FETCH_STATUS = -1\r\n                            BREAK\r\n                        IF @@FETCH_STATUS = 0\r\n                        BEGIN\r\n                            SET @query = 'REVOKE EXECUTE ON TYPE::[{0}].' + quotename(@objname) + ' FROM SPDataAccess'\r\n                            EXEC sp_executesql @query\r\n                        END\r\n                    END\r\n                    CLOSE c\r\n                    DEALLOCATE c\r\n                End\r\n                ";
		ExecuteDataDefinitionMethodCore(SqlSession, null, string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			schemaName,
			schemaName.ToUpper(CultureInfo.InvariantCulture)
		}), base.Log);
		ExecuteDataDefinitionMethodCore(SqlSession, null, string.Format(CultureInfo.InvariantCulture, format2, new object[2]
		{
			schemaName,
			schemaName.ToUpper(CultureInfo.InvariantCulture)
		}), base.Log);
	}

	internal static void EnsureVersionsTable(SqlSession sqlSession, ISqlSession isqlSession, SPLog log)
	{
		string text = ((sqlSession == null || !sqlSession.IsSqlAzure) ? ",FILLFACTOR=95" : "");
		string sqlscript = string.Format(CultureInfo.InvariantCulture, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Versions]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n            CREATE TABLE [dbo].[Versions] (\r\n                [VersionId]                 uniqueidentifier NOT NULL,\r\n                [Version]                   nvarchar(64) NOT NULL,\r\n                [Id]                        int IDENTITY NOT NULL,\r\n                [UserName]                  nvarchar(255) NULL,\r\n                [TimeStamp]                 datetime NULL,\r\n                [FinalizeTimeStamp]         datetime NULL,\r\n                [Mode]                      int NULL,\r\n                [ModeStack]                 int NULL,\r\n                [Updates]                   int DEFAULT 0 NOT NULL,\r\n                [Notes]                     nvarchar(1024) NULL,\r\n                CONSTRAINT [Versions_PK]    PRIMARY KEY CLUSTERED (VersionId, Id)\r\n            )\r\n            END\r\n            ELSE IF NOT EXISTS (SELECT * FROM sysobjects join syscolumns on sysobjects.id = syscolumns.id WHERE sysobjects.name='Versions' and syscolumns.name = 'TimeStamp')\r\n            BEGIN\r\n                ALTER TABLE [dbo].[Versions] DROP Versions_PK\r\n                ALTER TABLE [dbo].[Versions] ADD\r\n                    Id        int IDENTITY NOT NULL,\r\n                    UserName  nvarchar(255) NULL,\r\n                    TimeStamp datetime NULL,\r\n                    FinalizeTimeStamp datetime NULL,\r\n                    Mode      int NULL,\r\n                    ModeStack int NULL,\r\n                    Updates   int DEFAULT 0 NOT NULL,\r\n                    Notes     nvarchar(1024) NULL,\r\n                    CONSTRAINT Versions_PK PRIMARY KEY CLUSTERED (VersionId, Id)\r\n            END\r\n            IF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='Versions_PK' AND object_id=object_id(N'[dbo].[Versions]'))\r\n               OR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='Versions_PK' AND object_id=object_id(N'[dbo].[Versions]')))\r\n            BEGIN\r\n                ALTER INDEX [Versions_PK] ON [dbo].[Versions] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n                    {0}\r\n                    )\r\n            END\r\n            ", new object[1] { text });
		ExecuteDataDefinitionMethodCore(sqlSession, isqlSession, sqlscript, log);
	}

	internal static void ExecuteDataDefinitionMethodCore(SqlSession sqlSession, ISqlSession isqlSession, string sqlscript, SPLog log)
	{
		SqlCommand sqlCommand = null;
		log?.DebugTag(3408345u, string.Format(CultureInfo.InvariantCulture, "Executing SQL DDL Script."));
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
			log?.ErrorTag(3408346u, "Error running SQL DDL Script: {0}. {1}", (sqlscript.Length < 100) ? sqlscript : (sqlscript.Substring(0, 100) + "..."), ex);
			throw;
		}
		finally
		{
			sqlCommand?.Dispose();
		}
	}

	protected Version GetVersion(Guid id, Version defaultVersion)
	{
		return GetVersion(Database, id, defaultVersion, SqlSession, this);
	}

	internal static Version GetVersion(SPDatabase database, Guid id, Version defaultVersion, SqlSession session, SPDatabaseSequence sequence)
	{
		Version retval = defaultVersion;
		if (database != null && database.VersionsCache.TryGetValue(id, out retval))
		{
			if (sequence != null && sequence.Log.ShouldLog(LogLevel.Debug))
			{
				sequence.Log.DebugTag(21304153u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for Database [{0}] from cache with version Id {3}, Status = {1}.", database.Name, database.Status, retval, id));
			}
			return retval;
		}
		if (session == null)
		{
			string text = "Could not get a SqlSession to the default Database";
			sequence?.Log.ErrorTag(2459599u, text);
			throw new SPDatabaseException(text);
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make(SPSqlScript.GetVersion);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
			sqlParameter.Direction = ParameterDirection.Output;
			Version version = null;
			Dictionary<Guid, Version> dictionary = new Dictionary<Guid, Version>();
			using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					if (!sqlDataReader.IsDBNull(0) && !sqlDataReader.IsDBNull(1))
					{
						Guid guid = sqlDataReader.GetGuid(0);
						version = new Version(sqlDataReader.GetString(1));
						if (guid == id)
						{
							retval = version;
						}
						dictionary[guid] = version;
					}
				}
			}
			if (database != null)
			{
				foreach (KeyValuePair<Guid, Version> item in dictionary)
				{
					database.VersionsCache[item.Key] = item.Value;
				}
			}
			if (retval == null && sequence != null)
			{
				sequence.Log.InfoTag(2459600u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Missing Version, Id = {0}.", new object[1] { id }));
				if (defaultVersion != null)
				{
					sequence.Log.InfoTag(2459601u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Defaulting to Version = {0}, Id = {1}.", new object[2] { defaultVersion, id }));
					try
					{
						sequence.SetVersion(id, defaultVersion);
					}
					catch (Exception ex)
					{
						sequence.Log.InfoTag(2459602u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Could not set version to [{0}] for version ID = {1}: {2}.", new object[3] { defaultVersion, id, ex }));
					}
				}
			}
		}
		if (sequence != null && sequence.Log.ShouldLog(LogLevel.Debug))
		{
			sequence.Log.DebugTag(2459605u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version {2} for Database [{0}] from database with version Id {3}, Status = {1}.", database.Name, database.Status, retval, id));
		}
		return retval;
	}

	protected void SetVersion(Guid id, Version version)
	{
		if (null == version)
		{
			base.Log.ErrorTag(2459603u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to null on Database [{0}] with version Id {2}, Status = {1}.", new object[3] { Database.Name, Database.Status, id }));
			throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Version cannot be null"));
		}
		ISqlSession sqlSession = null;
		if (base.RunningAction is SPDatabaseAction { SqlSession: not null } sPDatabaseAction)
		{
			sqlSession = sPDatabaseAction.SqlSession;
		}
		if (sqlSession == null)
		{
			Version version2 = GetVersion(id, null);
			if (version == version2)
			{
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(2459604u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} == {3} on Database [{0}] with version Id {4}, Status = {1} -- skipping.", Database.Name, Database.Status, version, version2, id));
				}
				return;
			}
			if (version2 != null && version < version2)
			{
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(21304154u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} < {3} on Database [{0}] with version Id {4}, Status = {1} -- skipping.", Database.Name, Database.Status, version, version2, id));
				}
				return;
			}
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304155u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set SchemaVersion to {2} from {3} on Database [{0}] with version Id {4}, Status = {1}.", Database.Name, Database.Status, version, version2, id));
			}
		}
		EnsureVersionsTable(SqlSession, sqlSession, base.Log);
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
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		if (Database != null)
		{
			Database.VersionsCache[id] = version;
		}
	}
}
