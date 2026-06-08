using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200039D RID: 925
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IUpgradable2
	{
		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06002C8C RID: 11404
		// (set) Token: 0x06002C8D RID: 11405
		TriState IsBackwardsCompatible { get; set; }
	}
}
