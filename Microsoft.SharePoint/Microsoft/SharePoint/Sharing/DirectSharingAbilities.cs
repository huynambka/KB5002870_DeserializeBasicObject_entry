using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E32 RID: 7730
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "75FDF241-5BBC-4C55-975A-D4BCD063D8BE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class DirectSharingAbilities
	{
		// Token: 0x17005BEC RID: 23532
		// (get) Token: 0x06013117 RID: 78103 RVA: 0x0075BD0C File Offset: 0x00759F0C
		// (set) Token: 0x06013118 RID: 78104 RVA: 0x0075BD14 File Offset: 0x00759F14
		[ClientCallableProperty(Name = "canAddInternalPrincipal", SetProperty = false)]
		internal SharingAbilityStatus CanAddInternalPrincipal { get; set; }

		// Token: 0x17005BED RID: 23533
		// (get) Token: 0x06013119 RID: 78105 RVA: 0x0075BD1D File Offset: 0x00759F1D
		// (set) Token: 0x0601311A RID: 78106 RVA: 0x0075BD25 File Offset: 0x00759F25
		[ClientCallableProperty(Name = "canAddExternalPrincipal", SetProperty = false)]
		internal SharingAbilityStatus CanAddExternalPrincipal { get; set; }

		// Token: 0x17005BEE RID: 23534
		// (get) Token: 0x0601311B RID: 78107 RVA: 0x0075BD2E File Offset: 0x00759F2E
		// (set) Token: 0x0601311C RID: 78108 RVA: 0x0075BD36 File Offset: 0x00759F36
		[ClientCallableProperty(Name = "canRequestGrantAccess", SetProperty = false)]
		internal SharingAbilityStatus CanRequestGrantAccess { get; set; }
	}
}
