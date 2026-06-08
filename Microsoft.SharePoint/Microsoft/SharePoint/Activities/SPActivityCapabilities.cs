using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000224 RID: 548
	[ClientCallableType(Name = "ActivityCapabilities", ServerTypeId = "9B700F82-8575-4600-9A6C-EBDB2F7F2759", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SPActivityCapabilities
	{
		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x001C724E File Offset: 0x001C544E
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x001C7256 File Offset: 0x001C5456
		[ClientCallableProperty(Name = "enabled", SetProperty = false)]
		public bool Enabled { get; set; }

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x001C725F File Offset: 0x001C545F
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x001C7267 File Offset: 0x001C5467
		[ClientCallableProperty(Name = "clientActivitiesEnabled", SetProperty = false)]
		public bool ClientActivitiesEnabled { get; set; }
	}
}
