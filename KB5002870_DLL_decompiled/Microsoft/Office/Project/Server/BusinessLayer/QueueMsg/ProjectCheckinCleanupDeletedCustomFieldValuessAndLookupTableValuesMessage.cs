using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Obsolete("This message is obsolete and is replaced by the more general ProjectCheckinCleanupProjectDataMessage. It should be removed in P15.")]
[Serializable]
internal class ProjectCheckinCleanupDeletedCustomFieldValuessAndLookupTableValuesMessage
{
	internal ProjectCheckinCleanupDeletedCustomFieldValuessAndLookupTableValuesMessage()
	{
	}
}
