using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPAppDeploymentGroupDependency
{
	internal abstract void Exchange();

	internal abstract void Exchange(IEnumerable<Task> tasks);

	internal abstract IEnumerable<Task> GetDestinationTasks(IEnumerable<Task> tasks);
}
