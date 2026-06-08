using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPObjectSecurity : IObjectSecurity
{
	public abstract IEnumerable<SPNamedObjectRights> NamedAccessRights { get; }

	internal virtual SPSecuritySubjectType SubjectType => SPSecuritySubjectType.Unspecified;

	IEnumerable<INamedAccessRights> IObjectSecurity.NamedAccessRights => NamedAccessRights;

	SPSecuritySubjectType IObjectSecurity.SubjectType => SubjectType;

	internal SPObjectSecurity()
	{
	}

	internal abstract SPAccessRule AccessRuleFactory(string subject, SPObjectRights allowedRights);

	public abstract IEnumerable<SPAccessRule> GetAccessRules(Type ruleType);

	public abstract void PurgeAccessRules();

	internal abstract void ModifyAccessRule(SPAccessControlModification modification, SPAccessRule rule);

	IAccessRule IObjectSecurity.AccessRuleFactory(string subject, IAccessRights allowedRights)
	{
		if (!(allowedRights is SPObjectRights allowedRights2))
		{
			throw new NotSupportedException();
		}
		return AccessRuleFactory(subject, allowedRights2);
	}

	IEnumerable<IAccessRule> IObjectSecurity.GetAccessRules()
	{
		foreach (SPAccessRule rule in GetAccessRules(typeof(SPAccessRule)))
		{
			if (rule != null)
			{
				yield return rule;
			}
		}
	}

	void IObjectSecurity.PurgeAccessRules()
	{
		PurgeAccessRules();
	}

	void IObjectSecurity.AddAccessRule(IAccessRule accessRule)
	{
		if (!(accessRule is SPAccessRule rule))
		{
			throw new NotSupportedException();
		}
		ModifyAccessRule(SPAccessControlModification.Add, rule);
	}
}
