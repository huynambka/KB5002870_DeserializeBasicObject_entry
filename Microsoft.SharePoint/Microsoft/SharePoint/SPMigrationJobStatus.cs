using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001663 RID: 5731
	[ClientCallableType(Name = "SPMigrationJobStatus", ServerTypeId = "{6F5420D8-0B1C-4212-9770-AD7A2E67B3C7}", SampleUrl = "{apiroot}/migration/GetMigrationJobStatus(({JobId})")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMigrationJobStatus
	{
		// Token: 0x17004713 RID: 18195
		// (get) Token: 0x0600E8BB RID: 59579 RVA: 0x005B1DAB File Offset: 0x005AFFAB
		// (set) Token: 0x0600E8BC RID: 59580 RVA: 0x005B1DB3 File Offset: 0x005AFFB3
		[ClientCallable]
		public Guid JobId { get; set; }

		// Token: 0x17004714 RID: 18196
		// (get) Token: 0x0600E8BD RID: 59581 RVA: 0x005B1DBC File Offset: 0x005AFFBC
		// (set) Token: 0x0600E8BE RID: 59582 RVA: 0x005B1DC4 File Offset: 0x005AFFC4
		[ClientCallable]
		public SPSite.SPMigrationJobState JobState { get; set; }
	}
}
