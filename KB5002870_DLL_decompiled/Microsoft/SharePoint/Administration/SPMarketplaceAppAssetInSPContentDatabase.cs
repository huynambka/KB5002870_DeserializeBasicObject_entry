using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration;

internal class SPMarketplaceAppAssetInSPContentDatabase : SPAppAssetInSPContentDatabase
{
	private string lastAppAssetId;

	private List<MarketplaceAsset> resultCollection = new List<MarketplaceAsset>();

	protected override IAppAsset First
	{
		get
		{
			if (resultCollection.Count > 0)
			{
				return resultCollection[0];
			}
			return null;
		}
	}

	protected override int BufferedItemCount => resultCollection.Count;

	public SPMarketplaceAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
		: base(database, rowLimit)
	{
		lastAppAssetId = string.Empty;
	}

	public override void DeleteMinAssetIdValue(IAppAsset value)
	{
		if (!(value is MarketplaceAsset marketplaceAsset))
		{
			return;
		}
		List<MarketplaceAsset> list = new List<MarketplaceAsset>();
		foreach (MarketplaceAsset item in resultCollection)
		{
			if (marketplaceAsset.CompareTo(item) == 0)
			{
				list.Add(item);
			}
		}
		foreach (MarketplaceAsset item2 in list)
		{
			resultCollection.Remove(item2);
		}
	}

	protected override void FetchMoreItemsFromDatabase()
	{
		ULS.SendTraceTag(905290u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Fetch assetIds from content database - Name: '{0}', Id : {1} which are greater than LastAssetId: '{2}' value. RowLimit : '{3}' ", base.ContentDatabase.Name, base.ContentDatabase.Id, lastAppAssetId, base.RowLimit));
		try
		{
			resultCollection.AddRange(SprocWrappers.GetDistinctMarkeplaceAssets(base.ContentDatabase.SqlSession, lastAppAssetId, base.RowLimit));
		}
		catch (SqlException)
		{
			resultCollection.Clear();
			base.IsErrorObserved = true;
			ULS.SendTraceTag(905291u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error observed while fetching assetId values from content database - Name : {0}, Id : {1}, LastAssetIdValue : {2}", new object[3]
			{
				base.ContentDatabase.Name,
				base.ContentDatabase.Id,
				lastAppAssetId
			}));
		}
		if (resultCollection != null && resultCollection.Count > 0)
		{
			lastAppAssetId = resultCollection[resultCollection.Count - 1].AssetId;
			ULS.SendTraceTag(2425673u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Last asset got from content database - Name : {0}, Id : {1}, LastAssetIdValue : {2}", new object[3]
			{
				base.ContentDatabase.Name,
				base.ContentDatabase.Id,
				lastAppAssetId
			}));
		}
	}
}
