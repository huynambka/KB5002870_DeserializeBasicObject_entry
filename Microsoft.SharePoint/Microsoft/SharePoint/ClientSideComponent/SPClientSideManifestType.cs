using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001066 RID: 4198
	[ClientCallableType(ServerTypeId = "04B81C8D-35A1-4575-8A53-B4FBC686524B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public enum SPClientSideManifestType
	{
		// Token: 0x04006182 RID: 24962
		Unknown,
		// Token: 0x04006183 RID: 24963
		Component,
		// Token: 0x04006184 RID: 24964
		Container
	}
}
