using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPAclSecurity<TAccessRightsEnum> : SPObjectSecurity where TAccessRightsEnum : struct
{
	private SPAcl<TAccessRightsEnum> m_Acl;

	private SPNamedAclRights<TAccessRightsEnum>[] m_NamedAccessRights;

	public override IEnumerable<SPNamedObjectRights> NamedAccessRights => m_NamedAccessRights;

	public SPAclSecurity(SPNamedAclRights<TAccessRightsEnum>[] namedAccessRights, SPAcl<TAccessRightsEnum> acl)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		m_NamedAccessRights = namedAccessRights ?? new SPNamedAclRights<TAccessRightsEnum>[0];
		m_Acl = acl;
	}

	internal override SPAccessRule AccessRuleFactory(string subject, SPObjectRights allowedRights)
	{
		TAccessRightsEnum allowedRights2 = default(TAccessRightsEnum);
		if (allowedRights != null)
		{
			SPAclRights<TAccessRightsEnum> sPAclRights = allowedRights as SPAclRights<TAccessRightsEnum>;
			if (null == sPAclRights)
			{
				throw new ArgumentOutOfRangeException("allowedRights");
			}
			allowedRights2 = sPAclRights.InternalRightsMask;
		}
		return new SPAclAccessRule<TAccessRightsEnum>(subject, allowedRights2);
	}

	public virtual IEnumerable<SPAclAccessRule<TAccessRightsEnum>> GetAccessRules()
	{
		foreach (SPAce<TAccessRightsEnum> ace in m_Acl)
		{
			yield return new SPAclAccessRule<TAccessRightsEnum>(ace);
		}
	}

	public override IEnumerable<SPAccessRule> GetAccessRules(Type ruleType)
	{
		if (!ruleType.IsAssignableFrom(typeof(SPAccessRule)))
		{
			yield break;
		}
		foreach (SPAce<TAccessRightsEnum> ace in m_Acl)
		{
			yield return new SPAclAccessRule<TAccessRightsEnum>(ace);
		}
	}

	public override void PurgeAccessRules()
	{
		m_Acl.Clear();
	}

	public virtual void AddAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		SPAce<TAccessRightsEnum> sPAce = m_Acl[rule.PrincipalName];
		if (sPAce == null)
		{
			SetAccessRule(rule);
			return;
		}
		SPAclRights<TAccessRightsEnum> sPAclRights = new SPAclRights<TAccessRightsEnum>(sPAce.GrantRightsMask) | new SPAclRights<TAccessRightsEnum>(rule.GrantRightsMask);
		sPAce.GrantRightsMask = sPAclRights.InternalRightsMask;
	}

	public virtual void RemoveAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		SPAce<TAccessRightsEnum> sPAce = m_Acl[rule.PrincipalName];
		if (sPAce != null)
		{
			if (rule.GrantRightsMask.Equals(sPAce.GrantRightsMask) && rule.DenyRightsMask.Equals(sPAce.DenyRightsMask))
			{
				m_Acl.Remove(rule.PrincipalName);
				return;
			}
			SPAclRights<TAccessRightsEnum> sPAclRights = (SPAclRights<TAccessRightsEnum>)new SPAclRights<TAccessRightsEnum>(sPAce.GrantRightsMask).Except(rule.AllowedObjectRights);
			sPAce.GrantRightsMask = sPAclRights.InternalRightsMask;
		}
	}

	public virtual void RemoveAccessRuleAll(SPAclAccessRule<TAccessRightsEnum> rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		m_Acl.Remove(rule.PrincipalName);
	}

	public virtual void SetAccessRule(SPAclAccessRule<TAccessRightsEnum> rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		if (rule.HasIdData)
		{
			m_Acl.Add(rule.PrincipalName, rule.PrincipalName, rule.BinaryIdType, rule.BinaryId, rule.GrantRightsMask, rule.DenyRightsMask);
		}
		else
		{
			m_Acl.Add(rule.PrincipalName, rule.GrantRightsMask, rule.DenyRightsMask);
		}
	}

	internal override void ModifyAccessRule(SPAccessControlModification modification, SPAccessRule accessRule)
	{
		if (accessRule == null)
		{
			throw new ArgumentNullException("accessRule");
		}
		if (!(accessRule is SPAclAccessRule<TAccessRightsEnum> sPAclAccessRule))
		{
			throw new NotSupportedException();
		}
		switch (modification)
		{
		case SPAccessControlModification.Add:
			AddAccessRule(sPAclAccessRule);
			break;
		case SPAccessControlModification.Remove:
			RemoveAccessRule(sPAclAccessRule);
			break;
		case SPAccessControlModification.RemoveAll:
			RemoveAccessRuleAll(sPAclAccessRule);
			break;
		case SPAccessControlModification.Set:
			SetAccessRule(sPAclAccessRule);
			break;
		default:
			throw new ArgumentOutOfRangeException("modification");
		}
	}

	public SPAcl<TAccessRightsEnum> ToAcl()
	{
		return m_Acl;
	}
}
