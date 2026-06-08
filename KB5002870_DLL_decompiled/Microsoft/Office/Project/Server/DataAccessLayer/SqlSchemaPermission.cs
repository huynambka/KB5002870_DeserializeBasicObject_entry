namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class SqlSchemaPermission : SqlPermissionInfo
{
	public static readonly SqlSchemaPermission Alter = new SqlSchemaPermission("ALTER", "AL");

	public static readonly SqlSchemaPermission CreateTable = new SqlSchemaPermission("CREATE TABLE", "CRTB");

	public static readonly SqlSchemaPermission CreateType = new SqlSchemaPermission("CREATE TYPE", "CRTY");

	public static readonly SqlSchemaPermission CreateView = new SqlSchemaPermission("CREATE VIEW", "CRVW");

	public static readonly SqlSchemaPermission CreateFunction = new SqlSchemaPermission("CREATE FUNCTION", "CRFN");

	public static readonly SqlSchemaPermission CreateProcedure = new SqlSchemaPermission("CREATE PROCEDURE", "CRPR");

	public static readonly SqlSchemaPermission CreateRole = new SqlSchemaPermission("CREATE ROLE", "CRRL");

	public static readonly SqlSchemaPermission CreateSchema = new SqlSchemaPermission("CREATE SCHEMA", "CRSM");

	public static readonly SqlSchemaPermission Delete = new SqlSchemaPermission("DELETE", "DL");

	public static readonly SqlSchemaPermission Execute = new SqlSchemaPermission("EXECUTE", "EX");

	public static readonly SqlSchemaPermission Insert = new SqlSchemaPermission("INSERT", "IN");

	public static readonly SqlSchemaPermission Select = new SqlSchemaPermission("SELECT", "SL");

	public static readonly SqlSchemaPermission Update = new SqlSchemaPermission("UPDATE", "UP");

	public static readonly SqlSchemaPermission ViewDefinition = new SqlSchemaPermission("VIEW DEFINITION", "VW");

	public static readonly SqlSchemaPermission References = new SqlSchemaPermission("REFERENCES", "RF");

	public static readonly SqlSchemaPermission[] NonPartitionedTablesPermissions = new SqlSchemaPermission[4] { Delete, Insert, Update, Select };

	private SqlSchemaPermission(string sqlString, string permissionType)
		: base(sqlString, permissionType)
	{
	}
}
