using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008DD RID: 2269
	[Guid("50D55252-597E-4C60-A130-E63941D69262")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPFileServiceKnownAppIdCollection : SPPersistedChildCollection<SPFileServiceKnownAppId>
	{
		// Token: 0x06005DCA RID: 24010 RVA: 0x002CC988 File Offset: 0x002CAB88
		internal SPFileServiceKnownAppIdCollection(SPPersistedObject parent)
			: base(parent)
		{
		}
	}
}
