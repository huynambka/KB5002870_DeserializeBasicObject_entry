using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B39 RID: 2873
	[Guid("4A835050-85FC-4716-ACC1-8C2FCA63D667")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPIisWebServiceApplicationPoolCollection : SPPersistedChildCollection<SPIisWebServiceApplicationPool>
	{
		// Token: 0x06007B30 RID: 31536 RVA: 0x0038AE9D File Offset: 0x0038909D
		internal SPIisWebServiceApplicationPoolCollection(SPIisWebServiceSettings parent)
			: base(parent)
		{
		}
	}
}
