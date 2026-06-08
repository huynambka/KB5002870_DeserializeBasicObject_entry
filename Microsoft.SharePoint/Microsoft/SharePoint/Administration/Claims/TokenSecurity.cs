using System;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA1 RID: 7073
	internal class TokenSecurity : NativeObjectSecurity
	{
		// Token: 0x0601196C RID: 72044 RVA: 0x006D2AC2 File Offset: 0x006D0CC2
		public TokenSecurity(SafeKernelObjectHandle tokenHandle, AccessControlSections accessControlSections)
			: base(false, ResourceType.KernelObject, tokenHandle, accessControlSections)
		{
		}

		// Token: 0x17005607 RID: 22023
		// (get) Token: 0x0601196D RID: 72045 RVA: 0x006D2ACE File Offset: 0x006D0CCE
		public override Type AccessRightType
		{
			get
			{
				return typeof(TokenAccessRights);
			}
		}

		// Token: 0x0601196E RID: 72046 RVA: 0x006D2ADA File Offset: 0x006D0CDA
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new TokenAccessRule(identityReference, (TokenAccessRights)accessMask, type);
		}

		// Token: 0x17005608 RID: 22024
		// (get) Token: 0x0601196F RID: 72047 RVA: 0x006D2AE5 File Offset: 0x006D0CE5
		public override Type AccessRuleType
		{
			get
			{
				return typeof(TokenAccessRule);
			}
		}

		// Token: 0x06011970 RID: 72048 RVA: 0x006D2AF1 File Offset: 0x006D0CF1
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new TokenAuditRule(identityReference, (TokenAccessRights)accessMask, flags);
		}

		// Token: 0x17005609 RID: 22025
		// (get) Token: 0x06011971 RID: 72049 RVA: 0x006D2AFC File Offset: 0x006D0CFC
		public override Type AuditRuleType
		{
			get
			{
				return typeof(TokenAuditRule);
			}
		}

		// Token: 0x06011972 RID: 72050 RVA: 0x006D2B08 File Offset: 0x006D0D08
		public void AddAccessRule(TokenAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06011973 RID: 72051 RVA: 0x006D2B11 File Offset: 0x006D0D11
		public void AddAuditRule(TokenAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x06011974 RID: 72052 RVA: 0x006D2B1A File Offset: 0x006D0D1A
		public new void Persist(SafeHandle token, AccessControlSections includeSections)
		{
			base.Persist(token, includeSections);
		}
	}
}
