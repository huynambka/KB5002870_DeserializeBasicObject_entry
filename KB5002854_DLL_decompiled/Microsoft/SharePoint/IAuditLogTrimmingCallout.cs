using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAuditLogTrimmingCallout
{
	bool AuditLogTrimming(SPSite site, DateTime deleteEndDate);

	void AuditLogTrimmed(SPSite site, DateTime deleteEndDate);
}
