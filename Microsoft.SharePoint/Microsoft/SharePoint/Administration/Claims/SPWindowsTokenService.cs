using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA5 RID: 7077
	[Guid("ED43BF2A-DEF6-4E1A-935A-A6000BACDAED")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPWindowsTokenService : SPWindowsService
	{
		// Token: 0x06011979 RID: 72057 RVA: 0x006D2B50 File Offset: 0x006D0D50
		public SPWindowsTokenService()
		{
		}

		// Token: 0x0601197A RID: 72058 RVA: 0x006D2B58 File Offset: 0x006D0D58
		public SPWindowsTokenService(string name, SPFarm farm)
			: base(name, farm)
		{
			base.ProcessIdentity.CurrentIdentityType = IdentityType.LocalSystem;
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				this.AutoProvision = false;
				return;
			}
			this.AutoProvision = true;
		}

		// Token: 0x1700560C RID: 22028
		// (get) Token: 0x0601197B RID: 72059 RVA: 0x006D2B84 File Offset: 0x006D0D84
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceTypeName", new object[0]);
			}
		}

		// Token: 0x1700560D RID: 22029
		// (get) Token: 0x0601197C RID: 72060 RVA: 0x006D2B96 File Offset: 0x006D0D96
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceTypeDescription", new object[0]);
			}
		}

		// Token: 0x1700560E RID: 22030
		// (get) Token: 0x0601197D RID: 72061 RVA: 0x006D2BA8 File Offset: 0x006D0DA8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceDisplayName", new object[0]);
			}
		}
	}
}
