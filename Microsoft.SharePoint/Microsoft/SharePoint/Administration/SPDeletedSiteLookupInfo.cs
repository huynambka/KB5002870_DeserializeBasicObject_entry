using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000645 RID: 1605
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeletedSiteLookupInfo
	{
		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x00201599 File Offset: 0x001FF799
		// (set) Token: 0x06003F9E RID: 16286 RVA: 0x002015A1 File Offset: 0x001FF7A1
		public Guid SiteId { get; set; }

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06003F9F RID: 16287 RVA: 0x002015AA File Offset: 0x001FF7AA
		// (set) Token: 0x06003FA0 RID: 16288 RVA: 0x002015B2 File Offset: 0x001FF7B2
		public Guid DatabaseId { get; set; }

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06003FA1 RID: 16289 RVA: 0x002015BB File Offset: 0x001FF7BB
		// (set) Token: 0x06003FA2 RID: 16290 RVA: 0x002015C3 File Offset: 0x001FF7C3
		public Guid ApplicationId { get; set; }

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x002015CC File Offset: 0x001FF7CC
		// (set) Token: 0x06003FA4 RID: 16292 RVA: 0x002015D4 File Offset: 0x001FF7D4
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06003FA5 RID: 16293 RVA: 0x002015DD File Offset: 0x001FF7DD
		// (set) Token: 0x06003FA6 RID: 16294 RVA: 0x002015E5 File Offset: 0x001FF7E5
		public string Path { get; set; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x002015EE File Offset: 0x001FF7EE
		// (set) Token: 0x06003FA8 RID: 16296 RVA: 0x002015F6 File Offset: 0x001FF7F6
		public DateTime DeletionTime { get; set; }

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06003FA9 RID: 16297 RVA: 0x002015FF File Offset: 0x001FF7FF
		// (set) Token: 0x06003FAA RID: 16298 RVA: 0x00201607 File Offset: 0x001FF807
		public bool HostHeaderIsSiteName { get; set; }

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x00201610 File Offset: 0x001FF810
		// (set) Token: 0x06003FAC RID: 16300 RVA: 0x00201618 File Offset: 0x001FF818
		internal SPHostHeaderSiteUriScheme HostHeaderSiteUriScheme { get; set; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06003FAD RID: 16301 RVA: 0x00201621 File Offset: 0x001FF821
		// (set) Token: 0x06003FAE RID: 16302 RVA: 0x00201629 File Offset: 0x001FF829
		internal string AppSiteDomainId { get; set; }

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06003FAF RID: 16303 RVA: 0x00201632 File Offset: 0x001FF832
		// (set) Token: 0x06003FB0 RID: 16304 RVA: 0x0020163A File Offset: 0x001FF83A
		internal string SubscriptionName { get; set; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06003FB1 RID: 16305 RVA: 0x00201643 File Offset: 0x001FF843
		// (set) Token: 0x06003FB2 RID: 16306 RVA: 0x0020164B File Offset: 0x001FF84B
		internal List<SPSiteUrl> SiteUrls { get; set; }

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06003FB3 RID: 16307 RVA: 0x00201654 File Offset: 0x001FF854
		// (set) Token: 0x06003FB4 RID: 16308 RVA: 0x0020165C File Offset: 0x001FF85C
		internal string RedirectUrl { get; set; }
	}
}
