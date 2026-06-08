using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[ComVisible(false)]
internal enum AssignmentPropertyOrdinal
{
	Guid,
	LevelingDelay,
	CostIsValid,
	StatusManager,
	ManagerUpdated,
	OwnerGuid,
	Count
}
