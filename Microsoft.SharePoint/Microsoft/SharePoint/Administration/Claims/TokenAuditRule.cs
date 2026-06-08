using System;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA4 RID: 7076
	internal class TokenAuditRule : AuditRule
	{
		// Token: 0x06011977 RID: 72055 RVA: 0x006D2B3A File Offset: 0x006D0D3A
		public TokenAuditRule(IdentityReference identityReference, TokenAccessRights tokenRights, AuditFlags flags)
			: base(identityReference, (int)tokenRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x1700560B RID: 22027
		// (get) Token: 0x06011978 RID: 72056 RVA: 0x006D2B48 File Offset: 0x006D0D48
		public TokenAccessRights TokenAccessRights
		{
			get
			{
				return (TokenAccessRights)base.AccessMask;
			}
		}
	}
}
