using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Obsolete("O12 deprecated object. Do not use except for upgrade.", false)]
internal sealed class SharedDatabaseCollection : SPPersistedChildCollection<SharedDatabase>
{
	public SharedDatabaseCollection(SPDatabaseServiceInstance databaseService)
		: base((SPPersistedObject)(object)databaseService)
	{
	}
}
