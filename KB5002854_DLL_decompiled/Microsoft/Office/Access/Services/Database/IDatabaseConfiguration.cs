using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Database;

internal interface IDatabaseConfiguration : IDatabaseServerConfiguration
{
	string Collation { get; }

	string DatabaseName { get; }

	int LocaleId { get; }

	LoginConfiguration DatabaseLogin { get; }

	LoginConfiguration DatabaseCustomLogin { get; }

	DatabaseLoginTypes LoginTypesRetrieved { get; }

	IEnumerable<LoginConfiguration> Logins { get; }

	string DatabaseSize { get; }

	IDatabaseConfiguration GetSecondaryDatabaseConfiguration();
}
