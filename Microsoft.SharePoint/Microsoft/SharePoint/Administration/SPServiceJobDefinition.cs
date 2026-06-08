using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200091B RID: 2331
	[Guid("A52D9C20-97D9-4267-BC4A-58E42FB3557D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPServiceJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x060060E2 RID: 24802 RVA: 0x002DD48C File Offset: 0x002DB68C
		protected SPServiceJobDefinition()
		{
		}

		// Token: 0x060060E3 RID: 24803 RVA: 0x002DD494 File Offset: 0x002DB694
		protected SPServiceJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}
	}
}
