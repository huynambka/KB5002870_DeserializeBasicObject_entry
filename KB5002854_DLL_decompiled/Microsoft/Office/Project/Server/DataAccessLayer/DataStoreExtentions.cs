using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public static class DataStoreExtentions
{
	internal static string GetSchemaName(this DataStoreEnum store, IProjectServerSqlSession session)
	{
		return store.GetSchemaName(DatabaseType.Content);
	}

	internal static string GetSchemaName(this DataStoreEnum store, IProjectServerSqlSessionProvider sessionProvider)
	{
		return store.GetSchemaName(DatabaseType.Content);
	}
}
