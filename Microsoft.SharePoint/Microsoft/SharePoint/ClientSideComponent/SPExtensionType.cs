using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001061 RID: 4193
	[ClientCallableType(ServerTypeId = "8D9B097F-5E8C-4B6D-95D3-924B96FF21C0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public enum SPExtensionType
	{
		// Token: 0x04006160 RID: 24928
		Unknown,
		// Token: 0x04006161 RID: 24929
		FieldCustomizer,
		// Token: 0x04006162 RID: 24930
		ApplicationCustomizer,
		// Token: 0x04006163 RID: 24931
		ListViewCommandSet
	}
}
