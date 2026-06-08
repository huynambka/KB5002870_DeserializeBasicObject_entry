using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000671 RID: 1649
	internal class SPInternalAppAssetInSPContentDatabase : SPAppAssetInSPContentDatabase
	{
		// Token: 0x06004108 RID: 16648 RVA: 0x0020867C File Offset: 0x0020687C
		public SPInternalAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
			: base(database, rowLimit)
		{
			this.LastInternalAppAsset = new InternalAppAsset(Guid.Empty, database.WebApplication.Id, Guid.Empty);
		}

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06004109 RID: 16649 RVA: 0x002086B1 File Offset: 0x002068B1
		protected override int BufferedItemCount
		{
			get
			{
				return this.resultCollection.Count;
			}
		}

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x0600410A RID: 16650 RVA: 0x002086BE File Offset: 0x002068BE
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

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x0600410B RID: 16651 RVA: 0x002086DC File Offset: 0x002068DC
		// (set) Token: 0x0600410C RID: 16652 RVA: 0x002086E4 File Offset: 0x002068E4
		private protected InternalAppAsset LastInternalAppAsset { protected get; private set; }

		// Token: 0x0600410D RID: 16653 RVA: 0x002086F0 File Offset: 0x002068F0
		protected override void FetchMoreItemsFromDatabase()
		{
			ULS.SendTraceTag(1975763U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Fetching product Ids from content database - Name: '{0}', Id : {1} which are greater than last composite product Id: Subscripition Id: '{2}', WebApplication Id '{3}', and Product Id '{4}'. RowLimit : '{5}' ", new object[]
			{
				base.ContentDatabase.Name,
				base.ContentDatabase.Id,
				this.LastInternalAppAsset.SubscriptionId,
				this.LastInternalAppAsset.WebApplicationId,
				this.LastInternalAppAsset.ProductId,
				base.RowLimit
			}));
			try
			{
				List<InternalAppAsset> distinctInternalAssets = SprocWrappers.GetDistinctInternalAssets(base.ContentDatabase.SqlSession, this.LastInternalAppAsset, base.RowLimit);
				this.AddInternalAppAssets(distinctInternalAssets);
			}
			catch (SqlException)
			{
				this.resultCollection.Clear();
				base.IsErrorObserved = true;
				ULS.SendTraceTag(1975764U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error observed while fetching product Ids from content database - Name : {0}, Id : {1}, lastAppCompositeProductId : SubscriptionId: {2}, WebApplicationId: {3}, ProductId: {4}", new object[]
				{
					base.ContentDatabase.Name,
					base.ContentDatabase.Id,
					this.LastInternalAppAsset.SubscriptionId,
					this.LastInternalAppAsset.WebApplicationId,
					this.LastInternalAppAsset.ProductId
				}));
			}
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x00208860 File Offset: 0x00206A60
		protected void AddInternalAppAssets(List<InternalAppAsset> internalAppAssetList)
		{
			this.resultCollection.AddRange(internalAppAssetList);
			if (this.resultCollection.Count > 0)
			{
				this.LastInternalAppAsset = this.resultCollection[this.resultCollection.Count - 1];
				ULS.SendTraceTag(2425674U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Last asset got from content database - Name : {0}, Id : {1} is lastAppCompositeProductId : SubscriptionId: {2}, WebApplicationId: {3}, ProductId: {4}", new object[]
				{
					base.ContentDatabase.Name,
					base.ContentDatabase.Id,
					this.LastInternalAppAsset.SubscriptionId,
					this.LastInternalAppAsset.WebApplicationId,
					this.LastInternalAppAsset.ProductId
				}));
			}
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x0020892C File Offset: 0x00206B2C
		public override void DeleteMinAssetIdValue(IAppAsset appAsset)
		{
			InternalAppAsset internalAppAsset = appAsset as InternalAppAsset;
			if (internalAppAsset != null)
			{
				List<InternalAppAsset> list = new List<InternalAppAsset>();
				foreach (InternalAppAsset internalAppAsset2 in this.resultCollection)
				{
					if (internalAppAsset.CompareTo(internalAppAsset2) == 0)
					{
						list.Add(internalAppAsset2);
					}
				}
				foreach (InternalAppAsset internalAppAsset3 in list)
				{
					this.resultCollection.Remove(internalAppAsset3);
				}
			}
		}

		// Token: 0x040029D6 RID: 10710
		private List<InternalAppAsset> resultCollection = new List<InternalAppAsset>();
	}
}
