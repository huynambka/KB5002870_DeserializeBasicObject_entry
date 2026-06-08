using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000681 RID: 1665
	[ClientCallableType(Name = "AppSource")]
	public enum SPAppSource
	{
		// Token: 0x04002A42 RID: 10818
		InvalidSource,
		// Token: 0x04002A43 RID: 10819
		Marketplace,
		// Token: 0x04002A44 RID: 10820
		CorporateCatalog,
		// Token: 0x04002A45 RID: 10821
		DeveloperSite,
		// Token: 0x04002A46 RID: 10822
		ObjectModel,
		// Token: 0x04002A47 RID: 10823
		RemoteObjectModel,
		// Token: 0x04002A48 RID: 10824
		SiteCollectionCorporateCatalog
	}
}
