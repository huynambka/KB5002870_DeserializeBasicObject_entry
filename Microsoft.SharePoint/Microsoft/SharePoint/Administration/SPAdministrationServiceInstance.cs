using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200071F RID: 1823
	[Guid("C853A6D4-05B1-4d76-BD6A-BAFCE940F6E3")]
	internal class SPAdministrationServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x06004702 RID: 18178 RVA: 0x0022FD5C File Offset: 0x0022DF5C
		public SPAdministrationServiceInstance()
		{
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x0022FD64 File Offset: 0x0022DF64
		public SPAdministrationServiceInstance(string name, SPServer server, SPAdministrationService service)
			: base(name, server, service)
		{
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x0022FD6F File Offset: 0x0022DF6F
		public void AutoStart()
		{
			SPAdvApi32.SetServiceStartupType(base.Service.Name, 2);
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x0022FD82 File Offset: 0x0022DF82
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.DistributedCache == serverRole || SPServerRole.Search == serverRole || SPServerRole.Custom == serverRole;
		}
	}
}
