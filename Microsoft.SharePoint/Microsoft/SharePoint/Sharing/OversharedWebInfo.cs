using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3B RID: 7739
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "0fc442df-ffc5-4657-b790-694093b9bf73", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class OversharedWebInfo
	{
		// Token: 0x17005C17 RID: 23575
		// (get) Token: 0x06013172 RID: 78194 RVA: 0x0075C3EA File Offset: 0x0075A5EA
		// (set) Token: 0x06013173 RID: 78195 RVA: 0x0075C3F2 File Offset: 0x0075A5F2
		[ClientCallableProperty(Name = "hasUniqueRoleAssignmentsForList")]
		public bool HasUniqueRoleAssignmentsForList { get; set; }

		// Token: 0x17005C18 RID: 23576
		// (get) Token: 0x06013174 RID: 78196 RVA: 0x0075C3FB File Offset: 0x0075A5FB
		// (set) Token: 0x06013175 RID: 78197 RVA: 0x0075C403 File Offset: 0x0075A603
		[ClientCallableProperty(Name = "principals")]
		public List<Principal> Principals { get; set; }
	}
}
