using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B43 RID: 2883
	[Guid("1A9E359C-3E7D-4305-A515-FF5516D2796D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPIisWebServiceEndpointCollection : SPPersistedChildCollection<SPIisWebServiceEndpoint>
	{
		// Token: 0x06007B74 RID: 31604 RVA: 0x0038BB99 File Offset: 0x00389D99
		internal SPIisWebServiceEndpointCollection(SPIisWebServiceApplication serviceApplication)
			: base(serviceApplication)
		{
		}
	}
}
