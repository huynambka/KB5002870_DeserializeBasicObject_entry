using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SqlDatabaseRolesManager
{
	private const string ExistingDatabasePermissionsTableVariableName = "@existingDatabaseLevelPermissions";

	private const string ExistingSchemaPermissionsTableVariableName = "@existingSchemaLevelPermissions";

	private const string ExistingObjectPermissionsTableVariableName = "@existingObjectLevelPermissions";

	private ConcurrentDictionary<string, SqlDatabaseRoleDefinition> _rolesToChange = new ConcurrentDictionary<string, SqlDatabaseRoleDefinition>();

	public ISqlDatabaseRoleDefinition this[string roleName]
	{
		get
		{
			if (string.IsNullOrWhiteSpace(roleName))
			{
				throw new ArgumentNullException("roleName");
			}
			return _rolesToChange.GetOrAdd(roleName.ToLowerInvariant(), SqlDatabaseRoleDefinition.GetInstance(roleName));
		}
	}

	private IEnumerable<SqlDatabaseRoleDefinition> Roles => _rolesToChange.Values;

	public void EnsureSqlDatabaseRoles(IProjectServerSqlSession session)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		ULS.SendTraceTag(1979980u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ensuring database roles exist and they have the appropriate permissions");
		string text = string.Empty;
		try
		{
			SqlParameter resultParam;
			using (SqlCommand sqlCommand = BuildCommandForEnsuringDatabaseRolesAndTheirPermissions(Roles, session, out resultParam))
			{
				text = sqlCommand.CommandText;
				ULS.SendTraceTag(1979981u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Executing SQL command to ensure all database roles exist and they have the necessary permissions");
				SPMonitoredScope val = new SPMonitoredScope("Setting up database roles and permissions");
				try
				{
					session.ExecuteCommandNonQuery(sqlCommand);
					if ((int)resultParam.Value != 0)
					{
						throw new InvalidOperationException("SQL command reported failure");
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			ULS.SendTraceTag(1979982u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Successfully ensured all database roles and their permissions are set. Connection = {0}", session.ConnectionStringForLogging);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979983u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "SQL command for ensuring database roles: {0}", text);
			ULS.SendExceptionTag(1979984u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, "Failed to ensure the database role exist and they have the necessary permissions. Connection = {0}", session.ConnectionStringForLogging);
			throw;
		}
	}

	private static SqlCommand BuildCommandForEnsuringDatabaseRolesAndTheirPermissions(IEnumerable<SqlDatabaseRoleDefinition> roles, IProjectServerSqlSession session, out SqlParameter resultParam)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		SPMonitoredScope val = new SPMonitoredScope("Building SQL command for ensuring the database roles exist and have correct permissions");
		try
		{
			stringBuilder.AppendLine("SET @result = 0");
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			string roles2 = string.Join(", ", roles.Select((SqlDatabaseRoleDefinition role) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { role.Name.Replace("'", "''") })));
			foreach (SqlDatabaseRoleDefinition role in roles)
			{
				stringBuilder.AppendLine("----- Ensure database role exists ----");
				AppendCreateRoleStatement(stringBuilder, role.Name);
				if (role.DatabaseLevelPermissions.Any())
				{
					stringBuilder.AppendLine("----- Database level permissions -----");
					if (!flag)
					{
						AppendGetExistingDatabasePermissionsStatement(stringBuilder, roles2);
						flag = true;
					}
					AppendGrantAndRevokeDatabaseLevelPermissionsStatement(stringBuilder, role.Name, role.DatabaseLevelPermissions);
				}
				if (role.SchemaLevelPermissions.Any())
				{
					stringBuilder.AppendLine("----- Schema level permissions -----");
					if (!flag2)
					{
						AppendGetExistingSchemaPermissionsStatement(stringBuilder, roles2);
						flag2 = true;
					}
					AppendGrantAndRevokeSchemaLevelPermissionsStatement(stringBuilder, role.Name, role.SchemaLevelPermissions, session);
				}
				if (role.ObjectsLevelPermissions.Any())
				{
					stringBuilder.AppendLine("----- Object level permissions -----");
					if (!flag3)
					{
						AppendGetExistingObjectPermissionsStatement(stringBuilder, roles2);
						flag3 = true;
					}
					AppendGrantAndRevokeObjectsLevelPermissionsStatement(stringBuilder, role.Name, role.ObjectsLevelPermissions, session);
				}
			}
			AppendNestRoleStatement(stringBuilder, ProjectServerDatabaseRole.PSDataAccessRole, ContentDatabaseRole.SPDataAccessRole);
			AppendNestRoleStatement(stringBuilder, ProjectServerDatabaseRole.PSReportingSchemaAdmin, ContentDatabaseRole.SPDataAccessRole);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
		sqlCommand.CommandType = CommandType.Text;
		resultParam = sqlCommand.Parameters.Add("@result", SqlDbType.Int);
		resultParam.Direction = ParameterDirection.Output;
		return sqlCommand;
	}

	private static void AppendCreateRoleStatement(StringBuilder commandText, string roleName)
	{
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n            IF NOT EXISTS (SELECT name FROM sys.sysusers WHERE issqlrole = 1 AND name = '{0}')\r\n            BEGIN\r\n                CREATE ROLE [{1}] AUTHORIZATION [dbo]\r\n                IF @@error <> 0 SET @result = 1\r\n            END", new object[2]
		{
			roleName.Replace("'", "''"),
			roleName.Replace("]", "]]")
		});
	}

	private static void AppendGetExistingDatabasePermissionsStatement(StringBuilder commandText, string roles)
	{
		string text = "RoleName, Permission, Operation";
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n               DECLARE {0} AS TABLE (RoleName SYSNAME, Permission NVARCHAR(4), Operation CHAR(1),\r\n               PRIMARY KEY ({1}))\r\n            ", new object[2] { "@existingDatabaseLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1})", new object[2] { "@existingDatabaseLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                SELECT\r\n                    Roles.name AS [RoleName],\r\n                    Perms.type AS [Permission],\r\n                    Perms.state AS [Operation]\r\n                FROM sys.database_permissions Perms\r\n                    JOIN sys.database_principals Roles ON Perms.grantee_principal_id = Roles.principal_id AND Roles.type = 'R' AND Roles.is_fixed_role = 0 AND Perms.class = 0\r\n                WHERE Roles.name in ({0})\r\n            ", new object[1] { roles });
		commandText.AppendLine("IF @@error <> 0 SET @result = 1");
	}

	private static void AppendGetExistingSchemaPermissionsStatement(StringBuilder commandText, string roles)
	{
		string text = "RoleName, Permission, Operation, SchemaName";
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n               DECLARE {0} AS TABLE (RoleName SYSNAME, Permission NVARCHAR(4), Operation CHAR(1), SchemaName SYSNAME,\r\n               PRIMARY KEY ({1}))\r\n            ", new object[2] { "@existingSchemaLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1})", new object[2] { "@existingSchemaLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                SELECT\r\n                    Roles.name AS [RoleName],\r\n                    Perms.type AS [Permission],\r\n                    Perms.state AS [Operation],\r\n                    DbSchema.name AS [SchemaName]\r\n                FROM sys.database_permissions Perms\r\n                    JOIN sys.database_principals Roles ON Perms.grantee_principal_id = Roles.principal_id AND Roles.type = 'R' AND Roles.is_fixed_role = 0 AND Perms.class = 3\r\n                    JOIN sys.schemas DbSchema ON Perms.major_id = DbSchema.schema_id\r\n                WHERE Roles.name in ({0})\r\n            ", new object[1] { roles });
		commandText.AppendLine("IF @@error <> 0 SET @result = 1");
	}

	private static void AppendGetExistingObjectPermissionsStatement(StringBuilder commandText, string roles)
	{
		string text = "RoleName, Permission, Operation, SchemaName, ObjectName";
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n               DECLARE {0} AS TABLE (RoleName SYSNAME, Permission NVARCHAR(4), Operation CHAR(1), SchemaName SYSNAME, ObjectName SYSNAME,\r\n               PRIMARY KEY ({1}))\r\n            ", new object[2] { "@existingObjectLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "INSERT INTO {0} ({1})", new object[2] { "@existingObjectLevelPermissions", text });
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                SELECT\r\n                    Roles.name AS [RoleName],\r\n                    Perms.type AS [Permission],\r\n                    Perms.state AS [Operation],\r\n                    DbSchemas.name AS [SchemaName],\r\n                    DbObjects.name AS [ObjectName]\r\n                FROM sys.database_permissions Perms\r\n                    JOIN sys.database_principals Roles ON Roles.principal_id = Perms.grantee_principal_id AND Roles.type = 'R' AND Roles.is_fixed_role = 0 AND Perms.class = 1\r\n                    JOIN sys.objects DbObjects ON DbObjects.object_id = Perms.major_id\r\n                    JOIN sys.schemas DbSchemas ON DbSchemas.schema_id = DbObjects.schema_id\r\n                WHERE Roles.name in ({0})\r\n            ", new object[1] { roles });
		commandText.AppendLine("IF @@error <> 0 SET @result = 1");
	}

	private static void AppendGrantAndRevokeDatabaseLevelPermissionsStatement(StringBuilder commandText, string roleName, IEnumerable<DatabasePermissionRecord> databaseLevelPermissions)
	{
		foreach (DatabasePermissionRecord databaseLevelPermission in databaseLevelPermissions)
		{
			commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF NOT EXISTS (SELECT RoleName from {0} where RoleName = '{1}' AND Permission = '{2}' AND Operation = '{3}')\r\n                BEGIN\r\n                    {4} {5} TO [{6}]{7}\r\n                    IF @@error <> 0 SET @result = 1\r\n                END\r\n                ", "@existingDatabaseLevelPermissions", roleName.Replace("'", "''"), databaseLevelPermission.Permission.Type, databaseLevelPermission.Operation.GetOperationSymbol(databaseLevelPermission.AllowGrant), databaseLevelPermission.Operation, databaseLevelPermission.Permission, roleName.Replace("]", "]]"), (databaseLevelPermission.Operation == PermissionOperation.Grant && databaseLevelPermission.AllowGrant) ? " WITH GRANT OPTION" : string.Empty);
		}
	}

	private static void AppendGrantAndRevokeSchemaLevelPermissionsStatement(StringBuilder commandText, string roleName, IEnumerable<SchemaPermissionRecord> schemaLevelPermissions, IProjectServerSqlSession session)
	{
		foreach (SchemaPermissionRecord schemaLevelPermission in schemaLevelPermissions)
		{
			commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF NOT EXISTS (SELECT RoleName from {0} where RoleName = '{1}' AND Permission = '{2}' AND Operation = '{3}' AND SchemaName = '{4}')\r\n                BEGIN\r\n                    {5} {6} ON SCHEMA::[{7}] TO [{8}]{9}\r\n                    IF @@error <> 0 SET @result = 1\r\n                END\r\n                ", "@existingSchemaLevelPermissions", roleName.Replace("'", "''"), schemaLevelPermission.Permission.Type, schemaLevelPermission.Operation.GetOperationSymbol(schemaLevelPermission.AllowGrant), schemaLevelPermission.Schema.GetSchemaName(session).Replace("'", "''"), schemaLevelPermission.Operation, schemaLevelPermission.Permission, schemaLevelPermission.Schema.GetSchemaName(session).Replace("]", "]]"), roleName.Replace("]", "]]"), (schemaLevelPermission.Operation == PermissionOperation.Grant && schemaLevelPermission.AllowGrant) ? " WITH GRANT OPTION" : string.Empty);
		}
	}

	private static void AppendGrantAndRevokeObjectsLevelPermissionsStatement(StringBuilder commandText, string roleName, IEnumerable<ObjectPermissionRecord> objectLevelPermissions, IProjectServerSqlSession session)
	{
		foreach (ObjectPermissionRecord objectLevelPermission in objectLevelPermissions)
		{
			commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF (NOT EXISTS (SELECT RoleName from {0} WHERE RoleName = '{1}' AND Permission = '{2}' AND Operation = '{3}' AND SchemaName = '{4}' AND ObjectName = '{5}')\r\n                    AND EXISTS (SELECT 1 from sys.objects where SCHEMA_NAME(schema_id)='{4}' and name='{5}'))\r\n                BEGIN\r\n                    {6} {7} ON OBJECT::{8} TO [{9}]{10}\r\n                    IF @@error <> 0 SET @result = 1\r\n                END\r\n                ", "@existingObjectLevelPermissions", roleName.Replace("'", "''"), objectLevelPermission.Permission.Type, objectLevelPermission.Operation.GetOperationSymbol(objectLevelPermission.AllowGrant), objectLevelPermission.Schema.GetSchemaName(session).Replace("'", "''"), objectLevelPermission.ObjectName.Replace("'", "''"), objectLevelPermission.Operation, objectLevelPermission.Permission, objectLevelPermission.GetObjectFullName(session), roleName.Replace("]", "]]"), (objectLevelPermission.Operation == PermissionOperation.Grant && objectLevelPermission.AllowGrant) ? " WITH GRANT OPTION" : string.Empty);
		}
	}

	private static void AppendNestRoleStatement(StringBuilder commandText, string parentRole, string nestedRole)
	{
		commandText.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF DATABASE_PRINCIPAL_ID('{0}') IS NOT NULL AND DATABASE_PRINCIPAL_ID('{1}') IS NOT NULL\r\n                BEGIN\r\n                    EXEC sp_addrolemember '{0}', '{1}'\r\n                END\r\n            ", new object[2] { parentRole, nestedRole });
	}
}
