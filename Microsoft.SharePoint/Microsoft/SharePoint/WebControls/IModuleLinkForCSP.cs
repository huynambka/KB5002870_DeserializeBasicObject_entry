using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002208 RID: 8712
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface IModuleLinkForCSP
	{
		// Token: 0x170065BC RID: 26044
		// (get) Token: 0x06015659 RID: 87641
		bool BypassManifestCache { get; }

		// Token: 0x170065BD RID: 26045
		// (get) Token: 0x0601565A RID: 87642
		// (set) Token: 0x0601565B RID: 87643
		string ManifestName { get; set; }

		// Token: 0x170065BE RID: 26046
		// (get) Token: 0x0601565C RID: 87644
		// (set) Token: 0x0601565D RID: 87645
		string CSPNonce { get; set; }
	}
}
