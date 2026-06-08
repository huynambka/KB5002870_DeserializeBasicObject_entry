using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Claims;

internal class TokenSecurity : NativeObjectSecurity
{
	public override Type AccessRightType => typeof(TokenAccessRights);

	public override Type AccessRuleType => typeof(TokenAccessRule);

	public override Type AuditRuleType => typeof(TokenAuditRule);

	public TokenSecurity(SafeKernelObjectHandle tokenHandle, AccessControlSections accessControlSections)
		: base(isContainer: false, ResourceType.KernelObject, tokenHandle, accessControlSections)
	{
	}

	public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
	{
		return new TokenAccessRule(identityReference, (TokenAccessRights)accessMask, type);
	}

	public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
	{
		return new TokenAuditRule(identityReference, (TokenAccessRights)accessMask, flags);
	}

	public void AddAccessRule(TokenAccessRule rule)
	{
		AddAccessRule((AccessRule)rule);
	}

	public void AddAuditRule(TokenAuditRule rule)
	{
		AddAuditRule((AuditRule)rule);
	}

	public new void Persist(SafeHandle token, AccessControlSections includeSections)
	{
		base.Persist(token, includeSections);
	}
}
