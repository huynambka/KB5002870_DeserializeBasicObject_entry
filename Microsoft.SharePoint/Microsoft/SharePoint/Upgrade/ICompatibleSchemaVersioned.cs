using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003056 RID: 12374
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ICompatibleSchemaVersioned
	{
		// Token: 0x170099F9 RID: 39417
		// (get) Token: 0x0601DEE3 RID: 122595
		Version BackwardsCompatibleSchemaVersion { get; }
	}
}
