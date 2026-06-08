using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D81 RID: 7553
	internal abstract class SPAppDeploymentGroupDependency
	{
		// Token: 0x06012A71 RID: 76401
		internal abstract void Exchange();

		// Token: 0x06012A72 RID: 76402
		internal abstract void Exchange(IEnumerable<Task> tasks);

		// Token: 0x06012A73 RID: 76403
		internal abstract IEnumerable<Task> GetDestinationTasks(IEnumerable<Task> tasks);
	}
}
