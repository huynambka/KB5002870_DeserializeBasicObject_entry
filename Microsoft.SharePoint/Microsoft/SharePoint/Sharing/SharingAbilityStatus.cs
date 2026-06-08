using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E34 RID: 7732
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "A07D70B0-03A8-4AAE-89F0-C07C460C1F67", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class SharingAbilityStatus
	{
		// Token: 0x17005BF6 RID: 23542
		// (get) Token: 0x0601312D RID: 78125 RVA: 0x0075BDC6 File Offset: 0x00759FC6
		// (set) Token: 0x0601312E RID: 78126 RVA: 0x0075BDCE File Offset: 0x00759FCE
		[ClientCallableProperty(Name = "enabled", SetProperty = false)]
		internal bool Enabled { get; set; }

		// Token: 0x17005BF7 RID: 23543
		// (get) Token: 0x0601312F RID: 78127 RVA: 0x0075BDD7 File Offset: 0x00759FD7
		// (set) Token: 0x06013130 RID: 78128 RVA: 0x0075BDDF File Offset: 0x00759FDF
		[ClientCallableProperty(Name = "disabledReason", SetProperty = false)]
		internal SharingCapabilityDisabledReason DisabledReason { get; set; }
	}
}
