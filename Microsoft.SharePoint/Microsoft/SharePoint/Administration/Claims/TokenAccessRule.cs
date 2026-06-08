using System;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA2 RID: 7074
	internal class TokenAccessRule : AccessRule
	{
		// Token: 0x06011975 RID: 72053 RVA: 0x006D2B24 File Offset: 0x006D0D24
		public TokenAccessRule(IdentityReference identityReference, TokenAccessRights tokenRights, AccessControlType type)
			: base(identityReference, (int)tokenRights, false, InheritanceFlags.None, PropagationFlags.None, type)
		{
		}

		// Token: 0x1700560A RID: 22026
		// (get) Token: 0x06011976 RID: 72054 RVA: 0x006D2B32 File Offset: 0x006D0D32
		public TokenAccessRights TokenAccessRights
		{
			get
			{
				return (TokenAccessRights)base.AccessMask;
			}
		}
	}
}
