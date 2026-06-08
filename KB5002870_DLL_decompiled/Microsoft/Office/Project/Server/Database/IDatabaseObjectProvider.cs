using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal interface IDatabaseObjectProvider
{
	void Initialize();

	IDictionary<string, IDatabaseObject> GetDatabaseObjects();
}
