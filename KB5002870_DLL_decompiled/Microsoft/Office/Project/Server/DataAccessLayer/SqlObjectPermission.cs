namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class SqlObjectPermission : SqlPermissionInfo
{
	public static readonly SqlObjectPermission Alter = new SqlObjectPermission("ALTER", "AL");

	public static readonly SqlObjectPermission Delete = new SqlObjectPermission("DELETE", "DL");

	public static readonly SqlObjectPermission Execute = new SqlObjectPermission("EXECUTE", "EX");

	public static readonly SqlObjectPermission Insert = new SqlObjectPermission("INSERT", "IN");

	public static readonly SqlObjectPermission Select = new SqlObjectPermission("SELECT", "SL");

	public static readonly SqlObjectPermission Update = new SqlObjectPermission("UPDATE", "UP");

	public static readonly SqlObjectPermission ViewDefinition = new SqlObjectPermission("VIEW DEFINITION", "VW");

	public static readonly SqlObjectPermission[] DeniedOnPartitionedTables = new SqlObjectPermission[4] { Delete, Insert, Update, Select };

	private SqlObjectPermission(string sqlString, string permissionType)
		: base(sqlString, permissionType)
	{
	}
}
