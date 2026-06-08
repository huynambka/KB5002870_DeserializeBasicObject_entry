using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal interface INodeConsistencyQueryInterface
{
	object GetValue(int entityType, Guid entityKey, uint propertyId);

	IEnumerable<LinkData> GetAllLinksOnTask(Guid entityKey);

	IEnumerable<Guid> GetAllAssnForTask(Guid entityKey);
}
