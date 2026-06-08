using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[ComVisible(false)]
internal enum ResourcePropertyOrdinal
{
	Guid,
	From,
	To,
	CostIsValid,
	BookingType,
	IsTeam,
	DefaultOwnerGuid,
	Count
}
