using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SPMigrationJobStatus", ServerTypeId = "{6F5420D8-0B1C-4212-9770-AD7A2E67B3C7}", SampleUrl = "{apiroot}/migration/GetMigrationJobStatus(({JobId})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPMigrationJobStatus
{
	[ClientCallable]
	public Guid JobId { get; set; }

	[ClientCallable]
	public SPSite.SPMigrationJobState JobState { get; set; }
}
