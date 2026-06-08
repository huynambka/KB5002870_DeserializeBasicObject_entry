using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A80 RID: 2688
	[Guid("A3321D7A-A2DE-4CFD-B82A-22CC13734E5E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWellKnownAppPrincipalCollection : SPPersistedChildCollection<SPWellKnownAppPrincipal>
	{
		// Token: 0x060072DD RID: 29405 RVA: 0x0034DEF8 File Offset: 0x0034C0F8
		internal SPWellKnownAppPrincipalCollection(SPPersistedObject parent)
			: base(parent)
		{
		}
	}
}
