using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200063E RID: 1598
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface IObjectSecurity
	{
		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06003F2C RID: 16172
		IEnumerable<INamedAccessRights> NamedAccessRights { get; }

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06003F2D RID: 16173
		SPSecuritySubjectType SubjectType { get; }

		// Token: 0x06003F2E RID: 16174
		IAccessRule AccessRuleFactory(string subject, IAccessRights allowedRights);

		// Token: 0x06003F2F RID: 16175
		IEnumerable<IAccessRule> GetAccessRules();

		// Token: 0x06003F30 RID: 16176
		void PurgeAccessRules();

		// Token: 0x06003F31 RID: 16177
		void AddAccessRule(IAccessRule accessRule);
	}
}
