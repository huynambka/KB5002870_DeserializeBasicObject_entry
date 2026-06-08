using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal interface ISqlDatabaseRoleDefinition
{
	void Update(PermissionOperation action, SqlDatabasePermission permission, bool withGrant = false);

	void Update(PermissionOperation action, SqlSchemaPermission permission, DataStoreEnum schema, bool withGrant = false);

	void Update(PermissionOperation action, SqlObjectPermission permission, string databaseObjectName, DataStoreEnum schema, bool withGrant = false);
}
