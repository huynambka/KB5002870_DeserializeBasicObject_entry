using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Data.Sql;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

public class PartitionedDataSqlSchema : SqlSchema
{
	internal static List<string> EventLogTables;

	internal static string VersionsTableName;

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
	}

	internal static SqlSchema BuildPartitionedSchema(SqlConnection connection, string sourceDBSchema, string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
