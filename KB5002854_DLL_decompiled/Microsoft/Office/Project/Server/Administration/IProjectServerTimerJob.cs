using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Administration;

internal interface IProjectServerTimerJob
{
	string Name { get; }

	string DisplayName { get; }

	string Description { get; }

	SPSchedule Schedule { get; }
}
