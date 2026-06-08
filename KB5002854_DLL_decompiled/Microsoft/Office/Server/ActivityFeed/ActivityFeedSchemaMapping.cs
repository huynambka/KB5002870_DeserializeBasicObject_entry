using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace Microsoft.Office.Server.ActivityFeed;

internal class ActivityFeedSchemaMapping
{
	internal string ColumnName;

	internal Microsoft.Office.Server.ActivityFeed.WriteParameterType ColumnWriteBehavior;

	internal SqlDbType DatabaseType;

	internal MethodInfo GetMethod;

	internal string SProcParam;

	internal int Size;

	internal ActivityFeedSchemaMapping(string columnName, string sprocParam, Microsoft.Office.Server.ActivityFeed.WriteParameterType columnWriteBehavior, SqlDbType databaseType, int size, MethodInfo getMethod)
	{
	}

	internal static SqlDataReader CallGet(Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] mapping, int[] colPos, object[] colVal, string sproc, ActivityManager mngr)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool TryGetValue(SqlDataReader reader, int colOrd, out object readerVal)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ParseValue<T>(SqlDataReader reader, int colOrd, ref T value)
	{
	}

	internal static void DeleteOne(Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] mapping, object obj, string sproc, ActivityManager mngr)
	{
	}

	internal static void InsertOrUpdateOne(Microsoft.Office.Server.ActivityFeed.ActivityFeedSchemaMapping[] mapping, object obj, string sproc, ActivityManager mngr, bool isInsert)
	{
	}
}
