using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002B7 RID: 695
	[Guid("6F71653C-737A-41F9-98AD-10958A2E412E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPausableJobDefinition : SPJobDefinition
	{
		// Token: 0x060022BF RID: 8895 RVA: 0x001E3F38 File Offset: 0x001E2138
		protected SPPausableJobDefinition()
		{
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x001E3F40 File Offset: 0x001E2140
		internal SPPausableJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: base(name, service, server, lockType)
		{
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x001E3F4D File Offset: 0x001E214D
		internal SPPausableJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
			: base(name, webApplication, server, lockType)
		{
		}

		// Token: 0x060022C2 RID: 8898
		public abstract void Execute(SPJobState jobState);

		// Token: 0x060022C3 RID: 8899 RVA: 0x001E3F5A File Offset: 0x001E215A
		public sealed override void Execute(Guid targetInstanceId)
		{
			throw new NotImplementedException();
		}
	}
}
