using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019CE RID: 6606
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsProviderCollection : SPPersistedChildCollection<SPDiagnosticsProvider>
	{
		// Token: 0x06010A68 RID: 68200 RVA: 0x00663803 File Offset: 0x00661A03
		public SPDiagnosticsProviderCollection(SPTimerService service)
			: base(service)
		{
		}
	}
}
