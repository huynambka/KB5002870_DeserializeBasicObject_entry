using System;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A8 RID: 1704
	internal class InternalAppStateInfo : AppStateAssetInfo
	{
		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x0600431F RID: 17183 RVA: 0x00213458 File Offset: 0x00211658
		// (set) Token: 0x06004320 RID: 17184 RVA: 0x00213460 File Offset: 0x00211660
		internal Guid SubscriptionId { get; private set; }

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06004321 RID: 17185 RVA: 0x00213469 File Offset: 0x00211669
		// (set) Token: 0x06004322 RID: 17186 RVA: 0x00213471 File Offset: 0x00211671
		internal Guid WebApplicationId { get; private set; }

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06004323 RID: 17187 RVA: 0x0021347A File Offset: 0x0021167A
		// (set) Token: 0x06004324 RID: 17188 RVA: 0x00213482 File Offset: 0x00211682
		internal Guid ProductIdAsGuid
		{
			get
			{
				return this.productIdAsGuid;
			}
			private set
			{
				this.productIdAsGuid = value;
				base.ProductId = this.productIdAsGuid.ToString();
			}
		}

		// Token: 0x06004325 RID: 17189 RVA: 0x002134A2 File Offset: 0x002116A2
		internal InternalAppStateInfo(Guid productId, Guid webApplicationId, Guid subscriptionId, Version appVersion, AppState appState)
		{
			this.ProductIdAsGuid = productId;
			this.WebApplicationId = webApplicationId;
			this.SubscriptionId = subscriptionId;
			base.Version = appVersion;
			base.State = appState;
		}

		// Token: 0x04002AD1 RID: 10961
		internal static readonly Guid[] FieldIds = new Guid[]
		{
			GuidConstants.ProductIDFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.SupportUrlFieldID
		};

		// Token: 0x04002AD2 RID: 10962
		private Guid productIdAsGuid = Guid.Empty;
	}
}
