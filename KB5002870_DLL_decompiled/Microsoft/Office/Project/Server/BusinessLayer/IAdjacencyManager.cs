using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IAdjacencyManager
{
	void AddLink(Guid item1, Guid item2, RelationshipType relationship);

	void RemoveLink(Guid item1, Guid item2);

	ScheduleContext GetContext(ICollection projectIDs, Hashtable allProjectIDs);
}
