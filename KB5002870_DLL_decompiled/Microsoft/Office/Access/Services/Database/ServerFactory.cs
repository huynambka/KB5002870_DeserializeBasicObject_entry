using System;

namespace Microsoft.Office.Access.Services.Database;

internal static class ServerFactory
{
	internal static IServer Create(Guid serverId)
	{
		return Create(new DatabaseServerConfiguration(serverId));
	}

	internal static IServer Create(DatabaseContext databaseContext)
	{
		return Create(new DatabaseServerConfiguration(databaseContext));
	}

	internal static IServer Create(IDatabaseServerConfiguration configuration)
	{
		return SqlServerFactory.Create(configuration);
	}
}
