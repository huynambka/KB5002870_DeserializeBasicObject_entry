using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200070C RID: 1804
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPObjectSecurity : IObjectSecurity
	{
		// Token: 0x06004655 RID: 18005 RVA: 0x0022CB6A File Offset: 0x0022AD6A
		internal SPObjectSecurity()
		{
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06004656 RID: 18006
		public abstract IEnumerable<SPNamedObjectRights> NamedAccessRights { get; }

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06004657 RID: 18007 RVA: 0x0022CB72 File Offset: 0x0022AD72
		internal virtual SPSecuritySubjectType SubjectType
		{
			get
			{
				return SPSecuritySubjectType.Unspecified;
			}
		}

		// Token: 0x06004658 RID: 18008
		internal abstract SPAccessRule AccessRuleFactory(string subject, SPObjectRights allowedRights);

		// Token: 0x06004659 RID: 18009
		public abstract IEnumerable<SPAccessRule> GetAccessRules(Type ruleType);

		// Token: 0x0600465A RID: 18010
		public abstract void PurgeAccessRules();

		// Token: 0x0600465B RID: 18011
		internal abstract void ModifyAccessRule(SPAccessControlModification modification, SPAccessRule rule);

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x0600465C RID: 18012 RVA: 0x0022CB75 File Offset: 0x0022AD75
		IEnumerable<INamedAccessRights> IObjectSecurity.NamedAccessRights
		{
			get
			{
				return this.NamedAccessRights;
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x0600465D RID: 18013 RVA: 0x0022CB7D File Offset: 0x0022AD7D
		SPSecuritySubjectType IObjectSecurity.SubjectType
		{
			get
			{
				return this.SubjectType;
			}
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x0022CB88 File Offset: 0x0022AD88
		IAccessRule IObjectSecurity.AccessRuleFactory(string subject, IAccessRights allowedRights)
		{
			SPObjectRights spobjectRights = allowedRights as SPObjectRights;
			if (spobjectRights == null)
			{
				throw new NotSupportedException();
			}
			return this.AccessRuleFactory(subject, spobjectRights);
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x0022CD4C File Offset: 0x0022AF4C
		IEnumerable<IAccessRule> IObjectSecurity.GetAccessRules()
		{
			foreach (IAccessRule rule in this.GetAccessRules(typeof(SPAccessRule)))
			{
				if (rule != null)
				{
					yield return rule;
				}
			}
			yield break;
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x0022CD69 File Offset: 0x0022AF69
		void IObjectSecurity.PurgeAccessRules()
		{
			this.PurgeAccessRules();
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x0022CD74 File Offset: 0x0022AF74
		void IObjectSecurity.AddAccessRule(IAccessRule accessRule)
		{
			SPAccessRule spaccessRule = accessRule as SPAccessRule;
			if (spaccessRule == null)
			{
				throw new NotSupportedException();
			}
			this.ModifyAccessRule(SPAccessControlModification.Add, spaccessRule);
		}
	}
}
