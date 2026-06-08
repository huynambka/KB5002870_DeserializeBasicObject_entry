using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A7B RID: 2683
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebServiceCollection : SPPersistedChildCollection<SPWebService>
	{
		// Token: 0x060072BD RID: 29373 RVA: 0x0034D3D1 File Offset: 0x0034B5D1
		public SPWebServiceCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
