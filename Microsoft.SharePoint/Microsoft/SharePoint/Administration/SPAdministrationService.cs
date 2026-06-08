using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071C RID: 1820
	[Guid("D8FB1C93-459A-47ee-AD04-25DDA0B3B630")]
	internal class SPAdministrationService : SPWindowsService
	{
		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x060046D3 RID: 18131 RVA: 0x0022F4DE File Offset: 0x0022D6DE
		internal override bool IsMonitorable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060046D4 RID: 18132 RVA: 0x0022F4E1 File Offset: 0x0022D6E1
		public SPAdministrationService()
		{
		}

		// Token: 0x060046D5 RID: 18133 RVA: 0x0022F4EC File Offset: 0x0022D6EC
		public SPAdministrationService(string name, SPFarm farm)
			: base(name, farm)
		{
			SPProcessIdentity processIdentity = base.ProcessIdentity;
			processIdentity.CurrentIdentityType = IdentityType.LocalSystem;
			processIdentity.IsCredentialUpdateEnabled = false;
			processIdentity.IsCredentialDeploymentEnabled = false;
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x060046D6 RID: 18134 RVA: 0x0022F51D File Offset: 0x0022D71D
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("WssAdminServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x060046D7 RID: 18135 RVA: 0x0022F52F File Offset: 0x0022D72F
		public override string Description
		{
			get
			{
				return SPResource.GetString("WssAdminServiceDescription", new object[0]);
			}
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x060046D8 RID: 18136 RVA: 0x0022F541 File Offset: 0x0022D741
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}
	}
}
