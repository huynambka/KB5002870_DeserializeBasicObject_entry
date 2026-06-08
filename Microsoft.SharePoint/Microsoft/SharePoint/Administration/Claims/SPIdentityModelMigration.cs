using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B50 RID: 6992
	internal static class SPIdentityModelMigration
	{
		// Token: 0x170054FA RID: 21754
		// (get) Token: 0x06011658 RID: 71256 RVA: 0x006C5D3E File Offset: 0x006C3F3E
		public static bool UseIdfxCodeKillswitch
		{
			get
			{
				return SPKillSwitch.IsActivated(SPIdentityModelMigration.IdfxIdentityKillSwitch, "1/26/2018", "AuthZen_CleaningUpIdfxCode");
			}
		}

		// Token: 0x170054FB RID: 21755
		// (get) Token: 0x06011659 RID: 71257 RVA: 0x006C5D54 File Offset: 0x006C3F54
		public static bool UseDotNetIdentityCodePath
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400B76B RID: 46955
		private static readonly Guid IdfxIdentityKillSwitch = new Guid("A606239F-1095-4A56-9273-D8CDCD7D95FC");
	}
}
