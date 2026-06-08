using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E8 RID: 2280
	[Guid("DDFD10C5-864F-452E-A857-0D002E1C12FF")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPProofKeySetCollection : SPPersistedChildCollection<SPPersistedProofKeySet>
	{
		// Token: 0x06005E24 RID: 24100 RVA: 0x002CDB8D File Offset: 0x002CBD8D
		internal SPProofKeySetCollection(SPFileUrlRedirectManager fileUrlRedirectManager)
			: base(fileUrlRedirectManager)
		{
		}
	}
}
