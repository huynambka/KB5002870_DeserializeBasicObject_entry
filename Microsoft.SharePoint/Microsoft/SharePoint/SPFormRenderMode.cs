using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E3 RID: 5347
	[ClientCallableType(ServerTypeId = "b541a979-2251-4a29-84e8-4043ebd7f454", Name = "FormRenderMode", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal enum SPFormRenderMode
	{
		// Token: 0x0400892D RID: 35117
		Classic = 1,
		// Token: 0x0400892E RID: 35118
		Modern,
		// Token: 0x0400892F RID: 35119
		PowerApps,
		// Token: 0x04008930 RID: 35120
		Customized
	}
}
