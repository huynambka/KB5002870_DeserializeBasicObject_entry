using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ACF RID: 2767
	public interface IServiceStaticDeploymentMultiple : IServiceAdministration
	{
		// Token: 0x06007513 RID: 29971
		IList<SPServiceApplication> CreateStaticApplications();
	}
}
