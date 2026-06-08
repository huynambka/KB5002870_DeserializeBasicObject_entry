using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IProjectCleanupTask
{
	void ExecuteTask(IPlatformContext context);
}
