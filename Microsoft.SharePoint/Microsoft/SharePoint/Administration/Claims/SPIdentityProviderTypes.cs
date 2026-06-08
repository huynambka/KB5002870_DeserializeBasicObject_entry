using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B4C RID: 6988
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPIdentityProviderTypes
	{
		// Token: 0x170054F7 RID: 21751
		// (get) Token: 0x06011647 RID: 71239 RVA: 0x006C55AC File Offset: 0x006C37AC
		public static string Windows
		{
			get
			{
				return "windows";
			}
		}

		// Token: 0x170054F8 RID: 21752
		// (get) Token: 0x06011648 RID: 71240 RVA: 0x006C55B3 File Offset: 0x006C37B3
		public static string Forms
		{
			get
			{
				return "forms";
			}
		}

		// Token: 0x170054F9 RID: 21753
		// (get) Token: 0x06011649 RID: 71241 RVA: 0x006C55BA File Offset: 0x006C37BA
		public static string Trusted
		{
			get
			{
				return "trusted";
			}
		}
	}
}
