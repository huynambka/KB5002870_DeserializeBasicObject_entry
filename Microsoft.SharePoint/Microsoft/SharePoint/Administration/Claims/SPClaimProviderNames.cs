using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B4A RID: 6986
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPClaimProviderNames
	{
		// Token: 0x170054ED RID: 21741
		// (get) Token: 0x06011635 RID: 71221 RVA: 0x006C517C File Offset: 0x006C337C
		public static string ActiveDirectory
		{
			get
			{
				return "AD";
			}
		}

		// Token: 0x170054EE RID: 21742
		// (get) Token: 0x06011636 RID: 71222 RVA: 0x006C5183 File Offset: 0x006C3383
		public static string Forms
		{
			get
			{
				return "Forms";
			}
		}

		// Token: 0x170054EF RID: 21743
		// (get) Token: 0x06011637 RID: 71223 RVA: 0x006C518A File Offset: 0x006C338A
		public static string System
		{
			get
			{
				return "System";
			}
		}

		// Token: 0x170054F0 RID: 21744
		// (get) Token: 0x06011638 RID: 71224 RVA: 0x006C5191 File Offset: 0x006C3391
		public static string AllUsers
		{
			get
			{
				return "AllUsers";
			}
		}
	}
}
