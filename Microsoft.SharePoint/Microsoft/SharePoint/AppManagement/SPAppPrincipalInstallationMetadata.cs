using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003894 RID: 14484
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPAppPrincipalInstallationMetadata
	{
		// Token: 0x1700A8B6 RID: 43190
		// (get) Token: 0x06021886 RID: 137350 RVA: 0x00BB1554 File Offset: 0x00BAF754
		// (set) Token: 0x06021887 RID: 137351 RVA: 0x00BB155C File Offset: 0x00BAF75C
		public Guid ProductId
		{
			get
			{
				return this.productId;
			}
			set
			{
				this.productId = value;
			}
		}

		// Token: 0x1700A8B7 RID: 43191
		// (get) Token: 0x06021888 RID: 137352 RVA: 0x00BB1565 File Offset: 0x00BAF765
		// (set) Token: 0x06021889 RID: 137353 RVA: 0x00BB156D File Offset: 0x00BAF76D
		public string AssetId
		{
			get
			{
				return this.assetId;
			}
			set
			{
				this.assetId = value;
			}
		}

		// Token: 0x1700A8B8 RID: 43192
		// (get) Token: 0x0602188A RID: 137354 RVA: 0x00BB1576 File Offset: 0x00BAF776
		// (set) Token: 0x0602188B RID: 137355 RVA: 0x00BB157E File Offset: 0x00BAF77E
		public string ContentMarket
		{
			get
			{
				return this.contentMarket;
			}
			set
			{
				this.contentMarket = value;
			}
		}

		// Token: 0x1700A8B9 RID: 43193
		// (get) Token: 0x0602188C RID: 137356 RVA: 0x00BB1587 File Offset: 0x00BAF787
		// (set) Token: 0x0602188D RID: 137357 RVA: 0x00BB158F File Offset: 0x00BAF78F
		public SPAppSource AppSource
		{
			get
			{
				return this.appSource;
			}
			set
			{
				this.appSource = value;
			}
		}

		// Token: 0x0602188E RID: 137358 RVA: 0x00BB1598 File Offset: 0x00BAF798
		public SPAppPrincipalInstallationMetadata(Guid productId, string assetId, string contentMarket, SPAppSource appSource)
		{
			this.productId = productId;
			this.assetId = assetId;
			this.contentMarket = contentMarket;
			this.appSource = appSource;
		}

		// Token: 0x0401B073 RID: 110707
		private Guid productId;

		// Token: 0x0401B074 RID: 110708
		private string assetId;

		// Token: 0x0401B075 RID: 110709
		private string contentMarket;

		// Token: 0x0401B076 RID: 110710
		private SPAppSource appSource;
	}
}
