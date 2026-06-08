using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B0F RID: 2831
	[Guid("97803FE9-D1EE-4634-9A35-8A25D2728907")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPRoutingMachinePoolCollection : SPPersistedChildCollection<SPRoutingMachinePool>
	{
		// Token: 0x060079B5 RID: 31157 RVA: 0x003832CC File Offset: 0x003814CC
		public SPRoutingMachinePoolCollection(SPRequestManagementSettings parent)
			: base(parent)
		{
		}
	}
}
