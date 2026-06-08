using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E39 RID: 7737
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "77B744E6-3826-444B-AD34-59B8905A44BE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class PermissionCollection
	{
		// Token: 0x17005C12 RID: 23570
		// (get) Token: 0x06013166 RID: 78182 RVA: 0x0075C385 File Offset: 0x0075A585
		// (set) Token: 0x06013167 RID: 78183 RVA: 0x0075C38D File Offset: 0x0075A58D
		[ClientCallableProperty(Name = "principals")]
		public List<PrincipalInfo> Principals { get; set; }

		// Token: 0x17005C13 RID: 23571
		// (get) Token: 0x06013168 RID: 78184 RVA: 0x0075C396 File Offset: 0x0075A596
		// (set) Token: 0x06013169 RID: 78185 RVA: 0x0075C39E File Offset: 0x0075A59E
		[ClientCallableProperty(Name = "links")]
		public List<LinkInfo> Links { get; set; }

		// Token: 0x17005C14 RID: 23572
		// (get) Token: 0x0601316A RID: 78186 RVA: 0x0075C3A7 File Offset: 0x0075A5A7
		// (set) Token: 0x0601316B RID: 78187 RVA: 0x0075C3AF File Offset: 0x0075A5AF
		[ClientCallableProperty(Name = "siteAdmins")]
		public List<PrincipalInfo> SiteAdmins { get; set; }
	}
}
