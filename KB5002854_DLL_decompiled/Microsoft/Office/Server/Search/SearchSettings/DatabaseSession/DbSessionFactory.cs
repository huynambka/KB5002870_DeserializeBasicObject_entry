using System;

namespace Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

internal static class DbSessionFactory
{
	internal static IDbSession CreateDbSession(DbSessionConfig config)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (config.DbSessionType == DbSessionType.FailoverSqlSession)
		{
			return new FailoverSqlSession(config.ConnectionString);
		}
		throw new NotSupportedException(config.DbSessionType.ToString());
	}
}
