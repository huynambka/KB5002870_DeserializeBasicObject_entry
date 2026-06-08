using System;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001B23 RID: 6947
	public interface IMigrateEntityForWebApplicationCallback : IMigrateEntityCallback
	{
		// Token: 0x06011439 RID: 70713
		bool IntializaForWebApplication(SPWebApplication webApp);
	}
}
