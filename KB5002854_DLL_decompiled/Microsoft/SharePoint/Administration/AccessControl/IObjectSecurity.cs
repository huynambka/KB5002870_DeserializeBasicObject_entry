using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IObjectSecurity
{
	IEnumerable<INamedAccessRights> NamedAccessRights { get; }

	SPSecuritySubjectType SubjectType { get; }

	IAccessRule AccessRuleFactory(string subject, IAccessRights allowedRights);

	IEnumerable<IAccessRule> GetAccessRules();

	void PurgeAccessRules();

	void AddAccessRule(IAccessRule accessRule);
}
