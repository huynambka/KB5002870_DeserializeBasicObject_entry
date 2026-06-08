using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SqlDatabaseRoleDefinition : ISqlDatabaseRoleDefinition
{
	private readonly MultiplePermissionsRecord<DatabasePermissionRecord, SqlDatabasePermission> _databaseLevelPermissions = new MultiplePermissionsRecord<DatabasePermissionRecord, SqlDatabasePermission>();

	private readonly ConcurrentDictionary<DataStoreEnum, MultiplePermissionsRecord<SchemaPermissionRecord, SqlSchemaPermission>> _schemaLevelPermissions = new ConcurrentDictionary<DataStoreEnum, MultiplePermissionsRecord<SchemaPermissionRecord, SqlSchemaPermission>>();

	private readonly ConcurrentDictionary<Tuple<DataStoreEnum, string>, MultiplePermissionsRecord<ObjectPermissionRecord, SqlObjectPermission>> _objectLevelPermissions = new ConcurrentDictionary<Tuple<DataStoreEnum, string>, MultiplePermissionsRecord<ObjectPermissionRecord, SqlObjectPermission>>();

	public string Name { get; protected set; }

	internal IEnumerable<DatabasePermissionRecord> DatabaseLevelPermissions => _databaseLevelPermissions.Permissions;

	internal IEnumerable<ObjectPermissionRecord> ObjectsLevelPermissions
	{
		get
		{
			foreach (MultiplePermissionsRecord<ObjectPermissionRecord, SqlObjectPermission> objectPermissions in _objectLevelPermissions.Values)
			{
				foreach (ObjectPermissionRecord permission in objectPermissions.Permissions)
				{
					yield return permission;
				}
			}
		}
	}

	internal IEnumerable<SchemaPermissionRecord> SchemaLevelPermissions
	{
		get
		{
			foreach (MultiplePermissionsRecord<SchemaPermissionRecord, SqlSchemaPermission> schemaPermissions in _schemaLevelPermissions.Values)
			{
				foreach (SchemaPermissionRecord permission in schemaPermissions.Permissions)
				{
					yield return permission;
				}
			}
		}
	}

	protected SqlDatabaseRoleDefinition()
	{
	}

	public static SqlDatabaseRoleDefinition GetInstance(string roleName)
	{
		SqlDatabaseRoleDefinition sqlDatabaseRoleDefinition = new SqlDatabaseRoleDefinition();
		sqlDatabaseRoleDefinition.Name = roleName;
		return sqlDatabaseRoleDefinition;
	}

	public void Update(PermissionOperation action, SqlDatabasePermission permission, bool withGrant = false)
	{
		_databaseLevelPermissions.Add(DatabasePermissionRecord.GetInstance(permission, action, withGrant));
	}

	public void Update(PermissionOperation action, SqlSchemaPermission permission, DataStoreEnum schema, bool withGrant = false)
	{
		MultiplePermissionsRecord<SchemaPermissionRecord, SqlSchemaPermission> orAdd = _schemaLevelPermissions.GetOrAdd(schema, new MultiplePermissionsRecord<SchemaPermissionRecord, SqlSchemaPermission>());
		orAdd.Add(SchemaPermissionRecord.GetInstance(schema, permission, action, withGrant));
	}

	public void Update(PermissionOperation action, SqlObjectPermission permission, string databaseObjectName, DataStoreEnum schema, bool withGrant = false)
	{
		ObjectPermissionRecord instance = ObjectPermissionRecord.GetInstance(schema, databaseObjectName, permission, action, withGrant);
		MultiplePermissionsRecord<ObjectPermissionRecord, SqlObjectPermission> orAdd = _objectLevelPermissions.GetOrAdd(Tuple.Create(schema, databaseObjectName.ToLowerInvariant()), new MultiplePermissionsRecord<ObjectPermissionRecord, SqlObjectPermission>());
		orAdd.Add(instance);
	}
}
