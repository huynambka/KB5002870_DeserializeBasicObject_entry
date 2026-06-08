using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3A RID: 7738
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "91D5E7A9-FD99-4B7B-9F7F-ADCA1BF31F05", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class PrincipalInfo
	{
		// Token: 0x17005C15 RID: 23573
		// (get) Token: 0x0601316D RID: 78189 RVA: 0x0075C3C0 File Offset: 0x0075A5C0
		// (set) Token: 0x0601316E RID: 78190 RVA: 0x0075C3C8 File Offset: 0x0075A5C8
		[ClientCallableProperty(Name = "role")]
		public Role Role { get; set; }

		// Token: 0x17005C16 RID: 23574
		// (get) Token: 0x0601316F RID: 78191 RVA: 0x0075C3D1 File Offset: 0x0075A5D1
		// (set) Token: 0x06013170 RID: 78192 RVA: 0x0075C3D9 File Offset: 0x0075A5D9
		[ClientCallableProperty(Name = "principal")]
		public Principal Principal { get; set; }
	}
}
