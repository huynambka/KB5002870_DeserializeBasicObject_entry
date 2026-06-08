using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001996 RID: 6550
	[Guid("0EFBD5B3-2E49-4c35-9CB8-30B8FB3D6BA0")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsProviderJobDefinition : SPJobDefinition
	{
		// Token: 0x060108EB RID: 67819 RVA: 0x0065AA3A File Offset: 0x00658C3A
		protected SPDiagnosticsProviderJobDefinition()
		{
		}

		// Token: 0x060108EC RID: 67820 RVA: 0x0065AA42 File Offset: 0x00658C42
		protected SPDiagnosticsProviderJobDefinition(string name, SPService service, SPJobLockType lockType)
			: base(name, service, null, lockType)
		{
		}

		// Token: 0x060108ED RID: 67821 RVA: 0x0065AA4E File Offset: 0x00658C4E
		protected SPDiagnosticsProviderJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
			: base(name, webApplication, server, lockType)
		{
		}
	}
}
