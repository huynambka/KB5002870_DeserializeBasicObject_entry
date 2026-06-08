using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

internal class BlockPredictor
{
	private ReaderWriterLockSlim mLock = new ReaderWriterLockSlim();

	private Dictionary<Guid, BlockClickPredictModel> ModelsByTenant;

	internal BlockClickPredictModel Prior { get; set; }

	internal BlockPredictor()
	{
		ModelsByTenant = new Dictionary<Guid, BlockClickPredictModel>();
		Prior = new BlockClickPredictModel();
		Prior.CreateFromOOBPrior();
	}

	internal bool InMemoryModelIsStale(Guid tenantId, DateTime latestModelTimeStampFromSql)
	{
		if (ModelsByTenant.ContainsKey(tenantId))
		{
			return latestModelTimeStampFromSql > ModelsByTenant[tenantId].LastObservationTime;
		}
		return true;
	}

	internal void Add(Guid tenantId, BlockClickPredictModel m)
	{
		mLock.EnterWriteLock();
		try
		{
			ModelsByTenant.Add(tenantId, m);
		}
		finally
		{
			mLock.ExitWriteLock();
		}
	}

	internal DateTime GetLastObservationTime()
	{
		DateTime dateTime = DateTime.UtcNow - TimeSpan.FromDays(BlockClickPredictModel.OldestModelInDays);
		foreach (BlockClickPredictModel value in ModelsByTenant.Values)
		{
			if (value.LastObservationTime > dateTime)
			{
				dateTime = value.LastObservationTime;
			}
		}
		return dateTime;
	}

	internal void SetLastObservationTime(DateTime dt)
	{
		foreach (BlockClickPredictModel value in ModelsByTenant.Values)
		{
			value.LastObservationTime = dt;
		}
	}

	internal void AddQueryHashToHead(Guid tenantId, int qHash)
	{
		if (!ModelsByTenant.ContainsKey(tenantId))
		{
			BlockClickPredictModel blockClickPredictModel = new BlockClickPredictModel();
			blockClickPredictModel.CreateFromOOBPrior();
			ModelsByTenant.Add(tenantId, blockClickPredictModel);
		}
		ModelsByTenant[tenantId].AddQueryHashToHead(qHash);
	}

	internal double Predict(Guid tenantId, QueryLogPageImpressionBlock x)
	{
		double result = BlockClickPredictModel.ErrorPClick;
		if (ModelsByTenant.ContainsKey(tenantId))
		{
			result = ModelsByTenant[tenantId].Predict(x);
		}
		else if (Prior != null)
		{
			result = Prior.Predict(x);
		}
		return result;
	}

	internal void Update(QueryLogPageImpressionBlock x)
	{
		if (!ModelsByTenant.ContainsKey(x.TenantId))
		{
			BlockClickPredictModel blockClickPredictModel = new BlockClickPredictModel();
			blockClickPredictModel.CreateFromOOBPrior();
			ModelsByTenant.Add(x.TenantId, blockClickPredictModel);
		}
		ModelsByTenant[x.TenantId].Update(x);
	}

	internal void PruneQueryIds()
	{
		foreach (BlockClickPredictModel value in ModelsByTenant.Values)
		{
			value.PruneQueryIds();
		}
	}

	internal void WriteModels(SearchServiceApplication searchApp)
	{
		foreach (KeyValuePair<Guid, BlockClickPredictModel> item in ModelsByTenant)
		{
			Guid key = item.Key;
			BlockClickPredictModel value = item.Value;
			value.WriteModel(searchApp, key);
		}
	}
}
