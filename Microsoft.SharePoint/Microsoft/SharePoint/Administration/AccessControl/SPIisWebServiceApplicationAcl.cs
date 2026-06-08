using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B3C RID: 2876
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPIisWebServiceApplicationAcl : SPAcl<SPIisWebServiceApplicationRights>
	{
		// Token: 0x06007B38 RID: 31544 RVA: 0x0038B098 File Offset: 0x00389298
		internal SPIisWebServiceApplicationAcl()
		{
		}

		// Token: 0x06007B39 RID: 31545 RVA: 0x0038B0A0 File Offset: 0x003892A0
		internal SPIisWebServiceApplicationAcl(string persistedAcl)
			: base(persistedAcl)
		{
		}
	}
}
