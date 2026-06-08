using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SchemaPermissionRecord : PermissionRecord<SqlSchemaPermission>
{
	public DataStoreEnum Schema { get; private set; }

	private SchemaPermissionRecord()
	{
	}

	public static SchemaPermissionRecord GetInstance(DataStoreEnum schema, SqlSchemaPermission permission, PermissionOperation operation, bool allowGrant = false)
	{
		SchemaPermissionRecord schemaPermissionRecord = new SchemaPermissionRecord();
		schemaPermissionRecord.Permission = permission;
		schemaPermissionRecord.Operation = operation;
		schemaPermissionRecord.Schema = schema;
		return schemaPermissionRecord;
	}
}
