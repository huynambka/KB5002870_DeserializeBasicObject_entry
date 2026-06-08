using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001072 RID: 4210
	[ClientCallableType(ServerTypeId = "741214A4-77EC-4035-860F-2EF56A68F17F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public enum SPClientSideQueryStatus
	{
		// Token: 0x040061B4 RID: 25012
		Success,
		// Token: 0x040061B5 RID: 25013
		ErrorNotFound,
		// Token: 0x040061B6 RID: 25014
		ErrorDisabled,
		// Token: 0x040061B7 RID: 25015
		ErrorInvalidManifest,
		// Token: 0x040061B8 RID: 25016
		ErrorCustomScriptDisabled,
		// Token: 0x040061B9 RID: 25017
		ErrorFeatureNotEnabled
	}
}
