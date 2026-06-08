using System;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class EntityCreatedInfo : QueryableUpdateInfo
{
	internal Guid EntityUid { get; set; }

	internal int EntityType { get; set; }
}
