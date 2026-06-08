using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200070D RID: 1805
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPAclSecurity<TAccessRightsEnum> : SPObjectSecurity where TAccessRightsEnum : struct
	{
		// Token: 0x06004662 RID: 18018 RVA: 0x0022CD99 File Offset: 0x0022AF99
		public SPAclSecurity(SPNamedAclRights<TAccessRightsEnum>[] namedAccessRights, SPAcl<TAccessRightsEnum> acl)
		{
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			this.m_NamedAccessRights = namedAccessRights ?? new SPNamedAclRights<TAccessRightsEnum>[0];
			this.m_Acl = acl;
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x06004663 RID: 18019 RVA: 0x0022CDC7 File Offset: 0x0022AFC7
		public override IEnumerable<SPNamedObjectRights> NamedAccessRights
		{
			get
			{
				return (IEnumerable<SPNamedObjectRights>)this.m_NamedAccessRights;
			}
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x0022CDD4 File Offset: 0x0022AFD4
		internal override SPAccessRule AccessRuleFactory(string subject, SPObjectRights allowedRights)
		{
			TAccessRightsEnum taccessRightsEnum = default(TAccessRightsEnum);
			if (allowedRights != null)
			{
				SPAclRights<TAccessRightsEnum> spaclRights = allowedRights as SPAclRights<TAccessRightsEnum>;
				if (null == spaclRights)
				{
					throw new ArgumentOutOfRangeException("allowedRights");
				}
				taccessRightsEnum = spaclRights.InternalRightsMask;
			}
			return new SPAclAccessRule<TAccessRightsEnum>(subject, taccessRightsEnum);
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x0022CFA8 File Offset: 0x0022B1A8
		public virtual IEnumerable<SPAclAccessRule<TAccessRightsEnum>> GetAccessRules()
		{
			foreach (SPAce<TAccessRightsEnum> ace in this.m_Acl)
			{
				yield return new SPAclAccessRule<TAccessRightsEnum>(ace);
			}
			yield break;
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x0022D17C File Offset: 0x0022B37C
		public override IEnumerable<SPAccessRule> GetAccessRules(Type ruleType)
		{
			if (ruleType.IsAssignableFrom(typeof(SPAccessRule)))
			{
				foreach (SPAce<TAccessRightsEnum> ace in this.m_Acl)
				{
					yield return new SPAclAccessRule<TAccessRightsEnum>(ace);
				}
			}
			yield break;
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x0022D1A0 File Offset: 0x0022B3A0
		public override void PurgeAccessRules()
		{
			this.m_Acl.Clear();
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x0022D1B0 File Offset: 0x0022B3B0
		public virtual void AddAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			SPAce<TAccessRightsEnum> space = this.m_Acl[rule.PrincipalName];
			if (space == null)
			{
				this.SetAccessRule(rule);
				return;
			}
			SPAclRights<TAccessRightsEnum> spaclRights = new SPAclRights<TAccessRightsEnum>(space.GrantRightsMask) | new SPAclRights<TAccessRightsEnum>(rule.GrantRightsMask);
			space.GrantRightsMask = spaclRights.InternalRightsMask;
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x0022D210 File Offset: 0x0022B410
		public virtual void RemoveAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			SPAce<TAccessRightsEnum> space = this.m_Acl[rule.PrincipalName];
			if (space != null)
			{
				TAccessRightsEnum grantRightsMask = rule.GrantRightsMask;
				if (grantRightsMask.Equals(space.GrantRightsMask))
				{
					TAccessRightsEnum denyRightsMask = rule.DenyRightsMask;
					if (denyRightsMask.Equals(space.DenyRightsMask))
					{
						this.m_Acl.Remove(rule.PrincipalName);
						return;
					}
				}
				SPAclRights<TAccessRightsEnum> spaclRights = (SPAclRights<TAccessRightsEnum>)new SPAclRights<TAccessRightsEnum>(space.GrantRightsMask).Except(rule.AllowedObjectRights);
				space.GrantRightsMask = spaclRights.InternalRightsMask;
			}
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x0022D2BC File Offset: 0x0022B4BC
		public virtual void RemoveAccessRuleAll(SPAclAccessRule<TAccessRightsEnum> rule)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			this.m_Acl.Remove(rule.PrincipalName);
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0022D2E0 File Offset: 0x0022B4E0
		public virtual void SetAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			if (rule.HasIdData)
			{
				this.m_Acl.Add(rule.PrincipalName, rule.PrincipalName, rule.BinaryIdType, rule.BinaryId, rule.GrantRightsMask, rule.DenyRightsMask);
				return;
			}
			this.m_Acl.Add(rule.PrincipalName, rule.GrantRightsMask, rule.DenyRightsMask);
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x0022D354 File Offset: 0x0022B554
		internal override void ModifyAccessRule(SPAccessControlModification modification, SPAccessRule accessRule)
		{
			if (accessRule == null)
			{
				throw new ArgumentNullException("accessRule");
			}
			SPAclAccessRule<TAccessRightsEnum> spaclAccessRule = accessRule as SPAclAccessRule<TAccessRightsEnum>;
			if (spaclAccessRule == null)
			{
				throw new NotSupportedException();
			}
			switch (modification)
			{
			case SPAccessControlModification.Add:
				this.AddAccessRule(spaclAccessRule);
				return;
			case SPAccessControlModification.Remove:
				this.RemoveAccessRule(spaclAccessRule);
				return;
			case SPAccessControlModification.RemoveAll:
				this.RemoveAccessRuleAll(spaclAccessRule);
				return;
			case SPAccessControlModification.Set:
				this.SetAccessRule(spaclAccessRule);
				return;
			default:
				throw new ArgumentOutOfRangeException("modification");
			}
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x0022D3C5 File Offset: 0x0022B5C5
		public SPAcl<TAccessRightsEnum> ToAcl()
		{
			return this.m_Acl;
		}

		// Token: 0x04002C90 RID: 11408
		private SPAcl<TAccessRightsEnum> m_Acl;

		// Token: 0x04002C91 RID: 11409
		private SPNamedAclRights<TAccessRightsEnum>[] m_NamedAccessRights;
	}
}
