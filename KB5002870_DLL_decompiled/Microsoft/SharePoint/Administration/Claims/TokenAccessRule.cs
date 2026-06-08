using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims;

internal class TokenAccessRule : AccessRule
{
	public TokenAccessRights TokenAccessRights => (TokenAccessRights)base.AccessMask;

	public TokenAccessRule(IdentityReference identityReference, TokenAccessRights tokenRights, AccessControlType type)
		: base(identityReference, (int)tokenRights, isInherited: false, InheritanceFlags.None, PropagationFlags.None, type)
	{
	}
}
