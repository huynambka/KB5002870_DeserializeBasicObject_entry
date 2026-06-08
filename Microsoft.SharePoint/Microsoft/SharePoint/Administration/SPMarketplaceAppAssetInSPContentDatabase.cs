using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000670 RID: 1648
	internal class SPMarketplaceAppAssetInSPContentDatabase : SPAppAssetInSPContentDatabase
	{
		// Token: 0x06004103 RID: 16643 RVA: 0x002083DF File Offset: 0x002065DF
		public SPMarketplaceAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
			: base(database, rowLimit)
		{
			this.lastAppAssetId = string.Empty;
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06004104 RID: 16644 RVA: 0x002083FF File Offset: 0x002065FF
		protected override IAppAsset First
		{
			get
			{
				if (this.resultCollection.Count > 0)
				{
					return this.resultCollection[0];
				}
				return null;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06004105 RID: 16645 RVA: 0x0020841D File Offset: 0x0020661D
		protected override int BufferedItemCount
		{
			get
			{
				return this.resultCollection.Count;
			}
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x0020842C File Offset: 0x0020662C
		public override void DeleteMinAssetIdValue(IAppAsset value)
		{
			MarketplaceAsset marketplaceAsset = value as MarketplaceAsset;
			if (marketplaceAsset != null)
			{
				List<MarketplaceAsset> list = new List<MarketplaceAsset>();
				foreach (MarketplaceAsset marketplaceAsset2 in this.resultCollection)
				{
					if (marketplaceAsset.CompareTo(marketplaceAsset2) == 0)
					{
						list.Add(marketplaceAsset2);
					}
				}
				foreach (MarketplaceAsset marketplaceAsset3 in list)
				{
					this.resultCollection.Remove(marketplaceAsset3);
				}
			}
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x002084E0 File Offset: 0x002066E0
		protected override void FetchMoreItemsFromDatabase()
		{
			ULS.SendTraceTag(905290U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Fetch assetIds from content database - Name: '{0}', Id : {1} which are greater than LastAssetId: '{2}' value. RowLimit : '{3}' ", new object[]
			{
				base.ContentDatabase.Name,
				base.ContentDatabase.Id,
				this.lastAppAssetId,
				base.RowLimit
			}));
			try
			{
				this.resultCollection.AddRange(SprocWrappers.GetDistinctMarkeplaceAssets(base.ContentDatabase.SqlSession, this.lastAppAssetId, base.RowLimit));
			}
			catch (SqlException)
			{
				this.resultCollection.Clear();
				base.IsErrorObserved = true;
				ULS.SendTraceTag(905291U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error observed while fetching assetId values from content database - Name : {0}, Id : {1}, LastAssetIdValue : {2}", new object[]
				{
					base.ContentDatabase.Name,
					base.ContentDatabase.Id,
					this.lastAppAssetId
				}));
			}
			if (this.resultCollection != null && this.resultCollection.Count > 0)
			{
				this.lastAppAssetId = this.resultCollection[this.resultCollection.Count - 1].AssetId;
				ULS.SendTraceTag(2425673U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Last asset got from content database - Name : {0}, Id : {1}, LastAssetIdValue : {2}", new object[]
				{
					base.ContentDatabase.Name,
					base.ContentDatabase.Id,
					this.lastAppAssetId
				}));
			}
		}

		// Token: 0x040029D4 RID: 10708
		private string lastAppAssetId;

		// Token: 0x040029D5 RID: 10709
		private List<MarketplaceAsset> resultCollection = new List<MarketplaceAsset>();
	}
}
