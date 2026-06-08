using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D22 RID: 7458
	[ClientCallableType(Name = "MountPointInfo", ServerTypeId = "{30BC42FC-5AEB-4221-9BF1-6181619B9AA0}")]
	internal sealed class SPMountPointInfo
	{
		// Token: 0x0601270A RID: 75530 RVA: 0x007145A4 File Offset: 0x007127A4
		internal SPMountPointInfo(string name, Guid targetSiteId, Guid targetWebId, Guid targetItemUniqueId, Uri redirectUrl, Uri viewUrl)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (null == redirectUrl)
			{
				throw new ArgumentNullException("redirectUrl");
			}
			if (null == viewUrl)
			{
				throw new ArgumentNullException("viewUrl");
			}
			this.Name = name;
			this.SiteId = targetSiteId;
			this.WebId = targetWebId;
			this.ItemUniqueId = targetItemUniqueId;
			this.RedirectUrl = redirectUrl;
			this.ViewUrl = viewUrl;
		}

		// Token: 0x17005984 RID: 22916
		// (get) Token: 0x0601270B RID: 75531 RVA: 0x0071461C File Offset: 0x0071281C
		// (set) Token: 0x0601270C RID: 75532 RVA: 0x00714624 File Offset: 0x00712824
		[ClientCallableProperty(SetProperty = false)]
		internal string Name { get; private set; }

		// Token: 0x17005985 RID: 22917
		// (get) Token: 0x0601270D RID: 75533 RVA: 0x0071462D File Offset: 0x0071282D
		// (set) Token: 0x0601270E RID: 75534 RVA: 0x00714635 File Offset: 0x00712835
		internal Guid SiteId { get; private set; }

		// Token: 0x17005986 RID: 22918
		// (get) Token: 0x0601270F RID: 75535 RVA: 0x0071463E File Offset: 0x0071283E
		// (set) Token: 0x06012710 RID: 75536 RVA: 0x00714646 File Offset: 0x00712846
		internal Guid WebId { get; private set; }

		// Token: 0x17005987 RID: 22919
		// (get) Token: 0x06012711 RID: 75537 RVA: 0x0071464F File Offset: 0x0071284F
		// (set) Token: 0x06012712 RID: 75538 RVA: 0x00714657 File Offset: 0x00712857
		internal Guid ItemUniqueId { get; private set; }

		// Token: 0x17005988 RID: 22920
		// (get) Token: 0x06012713 RID: 75539 RVA: 0x00714660 File Offset: 0x00712860
		// (set) Token: 0x06012714 RID: 75540 RVA: 0x00714668 File Offset: 0x00712868
		[ClientCallableProperty(SetProperty = false)]
		internal Uri RedirectUrl { get; private set; }

		// Token: 0x17005989 RID: 22921
		// (get) Token: 0x06012715 RID: 75541 RVA: 0x00714671 File Offset: 0x00712871
		// (set) Token: 0x06012716 RID: 75542 RVA: 0x00714679 File Offset: 0x00712879
		internal Uri ViewUrl { get; private set; }
	}
}
