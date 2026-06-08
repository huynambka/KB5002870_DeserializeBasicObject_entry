using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3E RID: 7742
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "DC0D8514-F3B7-48CD-8E21-3FF6A489B052", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class DomainRestrictionSettings
	{
		// Token: 0x17005C26 RID: 23590
		// (get) Token: 0x0601319A RID: 78234 RVA: 0x0075C7AE File Offset: 0x0075A9AE
		// (set) Token: 0x0601319B RID: 78235 RVA: 0x0075C7B6 File Offset: 0x0075A9B6
		[ClientCallableProperty(Name = "domainRestrictionMode")]
		public SharingDomainRestrictionMode DomainRestrictionMode { get; set; }

		// Token: 0x17005C27 RID: 23591
		// (get) Token: 0x0601319C RID: 78236 RVA: 0x0075C7BF File Offset: 0x0075A9BF
		// (set) Token: 0x0601319D RID: 78237 RVA: 0x0075C7C7 File Offset: 0x0075A9C7
		[ClientCallableProperty(Name = "restrictedDomains")]
		public string RestrictedDomains { get; set; }

		// Token: 0x17005C28 RID: 23592
		// (get) Token: 0x0601319E RID: 78238 RVA: 0x0075C7D0 File Offset: 0x0075A9D0
		// (set) Token: 0x0601319F RID: 78239 RVA: 0x0075C7D8 File Offset: 0x0075A9D8
		[ClientCallableProperty(Name = "domainRestrictionModeAtSite")]
		public SharingDomainRestrictionMode DomainRestrictionModeAtSite { get; set; }

		// Token: 0x17005C29 RID: 23593
		// (get) Token: 0x060131A0 RID: 78240 RVA: 0x0075C7E1 File Offset: 0x0075A9E1
		// (set) Token: 0x060131A1 RID: 78241 RVA: 0x0075C7E9 File Offset: 0x0075A9E9
		[ClientCallableProperty(Name = "restrictedDomainsAtSite")]
		public string RestrictedDomainsAtSite { get; set; }
	}
}
