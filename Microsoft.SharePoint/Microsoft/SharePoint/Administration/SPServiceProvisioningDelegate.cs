using System;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B5F RID: 2911
	// (Invoke) Token: 0x06007C2A RID: 31786
	internal delegate void SPServiceProvisioningDelegate(SPServiceApplicationProvisioningTask provisioningTask, SPServiceApplication serviceApplication, WindowsIdentity identity, Guid correlationId);
}
