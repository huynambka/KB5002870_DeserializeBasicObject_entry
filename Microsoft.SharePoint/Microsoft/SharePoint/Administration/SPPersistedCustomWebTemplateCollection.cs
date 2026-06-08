using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200095E RID: 2398
	[Guid("75C7C4A3-0FC7-4967-98E8-9FDF4FF9A2CA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPersistedCustomWebTemplateCollection : SPPersistedChildCollection<SPPersistedCustomWebTemplate>
	{
		// Token: 0x06006370 RID: 25456 RVA: 0x002EB7B6 File Offset: 0x002E99B6
		internal SPPersistedCustomWebTemplateCollection(SPPersistedObject parent)
			: base(parent)
		{
		}
	}
}
