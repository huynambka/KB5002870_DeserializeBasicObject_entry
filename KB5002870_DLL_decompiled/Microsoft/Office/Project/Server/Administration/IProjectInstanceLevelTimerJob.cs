using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.Administration;

internal interface IProjectInstanceLevelTimerJob : IProjectServerTimerJob
{
	bool IsReadOnlySafe { get; }

	void Execute(IPlatformContext context);
}
