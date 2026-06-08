using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001298 RID: 4760
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IAuditLogTrimmingCallout
	{
		// Token: 0x0600BC9C RID: 48284
		bool AuditLogTrimming(SPSite site, DateTime deleteEndDate);

		// Token: 0x0600BC9D RID: 48285
		void AuditLogTrimmed(SPSite site, DateTime deleteEndDate);
	}
}
