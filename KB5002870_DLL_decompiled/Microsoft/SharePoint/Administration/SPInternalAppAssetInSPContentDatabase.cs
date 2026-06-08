using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration;

internal class SPInternalAppAssetInSPContentDatabase : SPAppAssetInSPContentDatabase
{
	private List<InternalAppAsset> resultCollection = new List<InternalAppAsset>();

	protected override int BufferedItemCount => resultCollection.Count;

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

	protected InternalAppAsset LastInternalAppAsset { get; private set; }

	public SPInternalAppAssetInSPContentDatabase(SPContentDatabase database, int rowLimit)
		: base(database, rowLimit)
	{
		LastInternalAppAsset = new InternalAppAsset(Guid.Empty, database.WebApplication.Id, Guid.Empty);
	}

	protected override void FetchMoreItemsFromDatabase()
	{
		ULS.SendTraceTag(1975763u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Fetching product Ids from content database - Name: '{0}', Id : {1} which are greater than last composite product Id: Subscripition Id: '{2}', WebApplication Id '{3}', and Product Id '{4}'. RowLimit : '{5}' ", base.ContentDatabase.Name, base.ContentDatabase.Id, LastInternalAppAsset.SubscriptionId, LastInternalAppAsset.WebApplicationId, LastInternalAppAsset.ProductId, base.RowLimit));
		try
		{
			List<InternalAppAsset> distinctInternalAssets = SprocWrappers.GetDistinctInternalAssets(base.ContentDatabase.SqlSession, LastInternalAppAsset, base.RowLimit);
			AddInternalAppAssets(distinctInternalAssets);
		}
		catch (SqlException)
		{
			resultCollection.Clear();
			base.IsErrorObserved = true;
			ULS.SendTraceTag(1975764u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error observed while fetching product Ids from content database - Name : {0}, Id : {1}, lastAppCompositeProductId : SubscriptionId: {2}, WebApplicationId: {3}, ProductId: {4}", base.ContentDatabase.Name, base.ContentDatabase.Id, LastInternalAppAsset.SubscriptionId, LastInternalAppAsset.WebApplicationId, LastInternalAppAsset.ProductId));
		}
	}

	protected void AddInternalAppAssets(List<InternalAppAsset> internalAppAssetList)
	{
		resultCollection.AddRange(internalAppAssetList);
		if (resultCollection.Count > 0)
		{
			LastInternalAppAsset = resultCollection[resultCollection.Count - 1];
			ULS.SendTraceTag(2425674u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Last asset got from content database - Name : {0}, Id : {1} is lastAppCompositeProductId : SubscriptionId: {2}, WebApplicationId: {3}, ProductId: {4}", base.ContentDatabase.Name, base.ContentDatabase.Id, LastInternalAppAsset.SubscriptionId, LastInternalAppAsset.WebApplicationId, LastInternalAppAsset.ProductId));
		}
	}

	public override void DeleteMinAssetIdValue(IAppAsset appAsset)
	{
		if (!(appAsset is InternalAppAsset internalAppAsset))
		{
			return;
		}
		List<InternalAppAsset> list = new List<InternalAppAsset>();
		foreach (InternalAppAsset item in resultCollection)
		{
			if (internalAppAsset.CompareTo(item) == 0)
			{
				list.Add(item);
			}
		}
		foreach (InternalAppAsset item2 in list)
		{
			resultCollection.Remove(item2);
		}
	}
}
