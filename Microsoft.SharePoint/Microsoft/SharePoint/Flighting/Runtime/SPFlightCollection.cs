using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB5 RID: 6837
	[Guid("AFA9216F-DC95-4ECC-AF7B-274B99F5F952")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFlightCollection : SPPersistedChildCollection<SPFlight>
	{
		// Token: 0x06011146 RID: 69958 RVA: 0x0069D733 File Offset: 0x0069B933
		internal SPFlightCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
