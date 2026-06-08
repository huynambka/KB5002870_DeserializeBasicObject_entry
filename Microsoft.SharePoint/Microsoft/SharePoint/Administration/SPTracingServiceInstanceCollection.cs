using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A39 RID: 2617
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPTracingServiceInstanceCollection : SPPersistedChildCollection<SPTracingServiceInstance>
	{
		// Token: 0x06006D33 RID: 27955 RVA: 0x00333C64 File Offset: 0x00331E64
		public SPTracingServiceInstanceCollection(SPServer server)
			: base(server)
		{
		}
	}
}
