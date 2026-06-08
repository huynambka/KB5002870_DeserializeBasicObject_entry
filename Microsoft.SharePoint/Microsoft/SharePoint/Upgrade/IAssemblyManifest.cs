using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200303A RID: 12346
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IAssemblyManifest
	{
		// Token: 0x170099B9 RID: 39353
		// (get) Token: 0x0601DE6F RID: 122479
		IList<Type> Delegates { get; }
	}
}
