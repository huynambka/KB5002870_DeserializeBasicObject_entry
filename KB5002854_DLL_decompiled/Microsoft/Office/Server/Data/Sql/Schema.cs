using System;

namespace Microsoft.Office.Server.Data.Sql;

internal class Schema
{
	public static SqlSchema GetSchema(string dbname)
	{
		if (dbname == "SSS")
		{
			return SSServiceDBSqlSchema.Schema;
		}
		if (dbname == "SSContentDB")
		{
			return SSContentDBSqlSchema.Schema;
		}
		throw new InvalidOperationException("Unknown database");
	}
}
