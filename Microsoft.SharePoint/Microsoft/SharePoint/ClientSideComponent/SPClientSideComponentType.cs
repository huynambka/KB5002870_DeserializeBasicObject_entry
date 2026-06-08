using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001060 RID: 4192
	[ClientCallableType(ServerTypeId = "028F1D63-579B-493A-ADF7-E050B9D9BF5D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public enum SPClientSideComponentType
	{
		// Token: 0x0400615A RID: 24922
		Unknown,
		// Token: 0x0400615B RID: 24923
		WebPart,
		// Token: 0x0400615C RID: 24924
		Application,
		// Token: 0x0400615D RID: 24925
		Library,
		// Token: 0x0400615E RID: 24926
		Extension
	}
}
