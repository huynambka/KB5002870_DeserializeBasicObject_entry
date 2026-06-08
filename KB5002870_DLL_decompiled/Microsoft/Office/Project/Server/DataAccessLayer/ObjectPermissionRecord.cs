using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ObjectPermissionRecord : PermissionRecord<SqlObjectPermission>
{
	public string ObjectName { get; private set; }

	public DataStoreEnum Schema { get; private set; }

	private ObjectPermissionRecord()
	{
	}

	public static ObjectPermissionRecord GetInstance(DataStoreEnum schema, string databaseObjectName, SqlObjectPermission permission, PermissionOperation operation, bool allowGrant = false)
	{
		ObjectPermissionRecord objectPermissionRecord = new ObjectPermissionRecord();
		objectPermissionRecord.ObjectName = databaseObjectName;
		objectPermissionRecord.Schema = schema;
		objectPermissionRecord.Permission = permission;
		objectPermissionRecord.Operation = operation;
		objectPermissionRecord.AllowGrant = allowGrant;
		return objectPermissionRecord;
	}

	public string GetObjectFullName(IProjectServerSqlSession session)
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2]
		{
			Schema.GetSchemaName(session).Replace("]", "]]"),
			ObjectName.Replace("]", "]]")
		});
	}
}
