using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3B RID: 3131
	[Guid("fd06c776-633c-408b-93c9-fe8fdd193970")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageServiceProxy : SPServiceProxy
	{
		// Token: 0x06008694 RID: 34452 RVA: 0x003BE9EF File Offset: 0x003BCBEF
		public SPUsageServiceProxy()
		{
		}

		// Token: 0x06008695 RID: 34453 RVA: 0x003BE9F7 File Offset: 0x003BCBF7
		internal SPUsageServiceProxy(SPFarm farm)
			: base(SPConstants.DefaultLocalObjectName, farm)
		{
		}

		// Token: 0x06008696 RID: 34454 RVA: 0x003BEA05 File Offset: 0x003BCC05
		internal SPUsageServiceProxy(string name, SPFarm farm)
			: this(farm)
		{
		}
	}
}
