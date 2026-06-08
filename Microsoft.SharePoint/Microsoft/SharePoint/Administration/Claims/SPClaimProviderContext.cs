using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B31 RID: 6961
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPClaimProviderContext
	{
		// Token: 0x060114CA RID: 70858 RVA: 0x006BA863 File Offset: 0x006B8A63
		internal SPClaimProviderContext()
		{
		}

		// Token: 0x1700547E RID: 21630
		// (get) Token: 0x060114CB RID: 70859 RVA: 0x006BA86B File Offset: 0x006B8A6B
		// (set) Token: 0x060114CC RID: 70860 RVA: 0x006BA873 File Offset: 0x006B8A73
		[Obsolete("Please use IsFullyAugmentedToken instead.")]
		public bool IsFullWindowsToken
		{
			get
			{
				return this.m_isFullyAugmentedToken;
			}
			internal set
			{
				this.m_isFullyAugmentedToken = value;
			}
		}

		// Token: 0x1700547F RID: 21631
		// (get) Token: 0x060114CD RID: 70861 RVA: 0x006BA87C File Offset: 0x006B8A7C
		// (set) Token: 0x060114CE RID: 70862 RVA: 0x006BA884 File Offset: 0x006B8A84
		public bool IsFullyAugmentedToken
		{
			get
			{
				return this.m_isFullyAugmentedToken;
			}
			internal set
			{
				this.m_isFullyAugmentedToken = value;
			}
		}

		// Token: 0x0400B719 RID: 46873
		private bool m_isFullyAugmentedToken;
	}
}
