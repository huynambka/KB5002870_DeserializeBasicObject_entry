using System;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class FieldUpdateInfo : QueryableUpdateInfo
{
	internal Guid EntityUid { get; set; }

	internal string Field { get; set; }

	internal int EntityType { get; set; }
}
