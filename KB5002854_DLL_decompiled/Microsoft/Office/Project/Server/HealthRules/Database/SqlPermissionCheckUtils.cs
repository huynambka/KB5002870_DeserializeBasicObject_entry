using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal static class SqlPermissionCheckUtils
{
	public static readonly HashSet<string> RoleNames;

	private static readonly string SelectExistingRoles;

	private static readonly string SelectGrantedDatabasePermissions;

	private static readonly string SelectGrantedSchemaPermissions;

	private static readonly string SelectGrantedObjectPermissions;

	private static readonly string SelectDeniedObjectPermissions;

	private static readonly string SelectRoleMemberNames;

	static SqlPermissionCheckUtils()
	{
		RoleNames = new HashSet<string>(new string[2]
		{
			ProjectServerDatabaseRole.PSDataAccessRole,
			ProjectServerDatabaseRole.PSReportingSchemaAdmin
		});
		SelectExistingRoles = string.Format(CultureInfo.InvariantCulture, "select distinct name from sys.database_principals with (nolock) where type='R' and is_fixed_role = 0 and name in ('{0}')", new object[1] { string.Join("', '", RoleNames) });
		SelectGrantedDatabasePermissions = "select DP.type as Permission from sys.database_permissions DP join sys.database_principals PR on DP.grantee_principal_id = PR.principal_id  join sysusers SU on SU.uid = DP.grantee_principal_id and SU.issqlrole = 1 and SU.name = @roleName where DP.class = 0 and DP.state in ('G', 'W')";
		SelectGrantedSchemaPermissions = "select DP.type as Permission from sys.database_permissions DP join sys.database_principals PR on DP.grantee_principal_id = PR.principal_id  join sysusers SU on SU.uid = DP.grantee_principal_id and SU.issqlrole = 1 and SU.name = @roleName  left join sys.schemas SS on SS.schema_id = DP.major_id where DP.class = 3 and DP.state in ('G', 'W') and SS.name = @schemaName";
		string text = "select DP.type as Permission from sys.database_permissions DP join sys.database_principals PR on DP.grantee_principal_id = PR.principal_id  join sysusers SU on SU.uid = DP.grantee_principal_id and SU.issqlrole = 1 and SU.name = @roleName  left join sys.objects SO on SO.object_id = DP.major_id  left join sys.schemas SS on SS.schema_id = SO.schema_id where DP.class = 1 and SS.name = @schemaName and SO.name = @objectName";
		SelectGrantedObjectPermissions = text + " and DP.state in ('G', 'W')";
		SelectDeniedObjectPermissions = text + " and DP.state in ('D')";
		SelectRoleMemberNames = "select users.name\r\n                                    from sys.database_principals users\r\n                                    inner join sys.database_role_members members\r\n\t                                    on users.principal_id=members.member_principal_id\r\n                                    inner join sys.database_principals roles\r\n\t                                    on members.role_principal_id=roles.principal_id\r\n                                    where roles.name like @roleName";
	}

	public static HashSet<string> GetExistingRoles(IDatabaseHealthRuleContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		HashSet<string> hashSet = new HashSet<string>();
		using IProjectServerDataReader projectServerDataReader = context.ExecuteSelectAndReturnReader(SelectExistingRoles);
		while (projectServerDataReader.Read())
		{
			hashSet.Add(projectServerDataReader.GetString(0));
		}
		return hashSet;
	}

	public static HashSet<string> GetRoleMembers(IDatabaseHealthRuleContext context, string roleName)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (roleName == null)
		{
			throw new ArgumentNullException("roleName");
		}
		HashSet<string> hashSet = new HashSet<string>();
		using IProjectServerDataReader projectServerDataReader = context.ExecuteSelectAndReturnReader(string.Format(SelectRoleMemberNames, roleName));
		while (projectServerDataReader.Read())
		{
			hashSet.Add(projectServerDataReader.GetString(0));
		}
		return hashSet;
	}

	public static HashSet<string> GetDatabasePermissions(IDatabaseHealthRuleContext context, PermissionOperation action, string roleName, string schemaName = null, string objectName = null)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrWhiteSpace(roleName))
		{
			throw new ArgumentException("roleName argument cannot be null or an empty string");
		}
		if (action != PermissionOperation.Grant && string.IsNullOrWhiteSpace(schemaName) && string.IsNullOrWhiteSpace(objectName))
		{
			throw new NotSupportedException("Deny/Revoke check on schemas or databases is not supported");
		}
		List<SqlParameter> list = new List<SqlParameter>();
		list.Add(new SqlParameter("@roleName", SqlDbType.NVarChar)
		{
			Value = roleName
		});
		string commandText;
		if (string.IsNullOrWhiteSpace(schemaName))
		{
			commandText = SelectGrantedDatabasePermissions;
		}
		else
		{
			if (string.IsNullOrWhiteSpace(objectName))
			{
				commandText = SelectGrantedSchemaPermissions;
			}
			else
			{
				commandText = ((action == PermissionOperation.Grant) ? SelectGrantedObjectPermissions : SelectDeniedObjectPermissions);
				list.Add(new SqlParameter("@objectName", SqlDbType.NVarChar)
				{
					Value = objectName
				});
			}
			list.Add(new SqlParameter("@schemaName", SqlDbType.NVarChar)
			{
				Value = schemaName
			});
		}
		HashSet<string> hashSet = new HashSet<string>();
		using IProjectServerDataReader projectServerDataReader = context.ExecuteSelectAndReturnReader(commandText, list.ToArray());
		while (projectServerDataReader.Read())
		{
			hashSet.Add(projectServerDataReader.GetString(0).TrimEnd());
		}
		return hashSet;
	}
}
