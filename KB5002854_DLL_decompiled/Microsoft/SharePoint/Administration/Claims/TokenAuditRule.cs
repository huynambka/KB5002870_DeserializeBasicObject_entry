using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims;

internal class TokenAuditRule : AuditRule
{
	public TokenAccessRights TokenAccessRights => (TokenAccessRights)base.AccessMask;

	public TokenAuditRule(IdentityReference identityReference, TokenAccessRights tokenRights, AuditFlags flags)
		: base(identityReference, (int)tokenRights, isInherited: false, InheritanceFlags.None, PropagationFlags.None, flags)
	{
	}
}
