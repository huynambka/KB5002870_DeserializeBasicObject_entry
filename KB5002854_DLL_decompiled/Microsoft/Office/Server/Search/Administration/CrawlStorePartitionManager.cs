using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

public class CrawlStorePartitionManager
{
	private SearchServiceApplication ssa;

	public CrawlStorePartitionManager(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)this.ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Cloned search service application was null.");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(this.ssa, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
	}

	public void RefreshSearchServiceApplication()
	{
		ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Cloned search service application was null.");
		}
	}

	public bool CrawlStoresAreUnbalanced()
	{
		RebalancerConfiguration config = RebalancerConfiguration.ReadFromRegistry(ssa);
		Rebalancer rebalancer = new Rebalancer(ssa, config);
		CrawlLog crawlLog = new CrawlLog(ssa);
		Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlLog.GetCrawlDatabaseInfo();
		List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(crawlDatabaseInfo.Values);
		return rebalancer.CrawlStoresAreUnbalanced(crawlDatabases);
	}

	public string[] GetHypotheticalPartitionMoves()
	{
		RebalancerConfiguration config = RebalancerConfiguration.ReadFromRegistry(ssa);
		Rebalancer rebalancer = new Rebalancer(ssa, config);
		CrawlLog crawlLog = new CrawlLog(ssa);
		Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlLog.GetCrawlDatabaseInfo();
		List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(crawlDatabaseInfo.Values);
		List<PartitionMove> list = rebalancer.Rebalance(crawlDatabases);
		List<string> list2 = new List<string>();
		foreach (PartitionMove item in list)
		{
			if (!ssa.CrawlStores.Contains(item.SourceDatabaseID))
			{
				ULS.SendTraceTag(2228635u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStorePartitionManager.GetHypotheticalPartitionMoves: Source database with ID {0} in the list of partition moves does not exist in the search service application's crawl store collection. Skipping.", item.SourceDatabaseID);
				continue;
			}
			if (!ssa.CrawlStores.Contains(item.DestinationDatabaseID))
			{
				ULS.SendTraceTag(2228637u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStorePartitionManager.GetHypotheticalPartitionMoves: Destination database with ID {0} in the list of partition moves does not exist in the search service application's crawl store collection. Skipping.", item.DestinationDatabaseID);
				continue;
			}
			CrawlStore crawlStore = ssa.CrawlStores[item.SourceDatabaseID];
			CrawlStore crawlStore2 = ssa.CrawlStores[item.DestinationDatabaseID];
			list2.Add(string.Format("Move partition {0} containing {1} documents from database {2} ID {3} to database {4} ID {5}. Estimated time to completion of {6}", item.PartitionID, item.DocumentCount, crawlStore.Name, crawlStore.Id, crawlStore2.Name, crawlStore2.Id, item.CurrentWorkItemStatus.TimeToCompletion.ToString("g", CultureInfo.CurrentUICulture)));
		}
		return list2.ToArray();
	}

	public Guid? BeginCrawlStoreRebalancing()
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		if (!CrawlStoresAreUnbalanced())
		{
			return null;
		}
		PartitionChangeController partitionChangeController = new PartitionChangeController(ssa);
		string failureMessage;
		Guid? result = partitionChangeController.RegisterPartitionChange(PartitionChangeType.Move, 0, out failureMessage);
		if (!result.HasValue)
		{
			throw new InvalidOperationException(failureMessage);
		}
		return result;
	}

	public Guid? BeginMovingDataOutOfCrawlStores(Guid[] crawlDatabaseIDs, bool rebalanceAfterDelete)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		if (crawlDatabaseIDs.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.CrawlStoreRebalancingOM_NoCrawlDatabasesSupplied_ExceptionString));
		}
		Guid? result = null;
		PartitionMoveStateAccessor partitionMoveStateAccessor = null;
		PartitionChangeController partitionChangeController = null;
		try
		{
			partitionChangeController = new PartitionChangeController(ssa);
			result = partitionChangeController.RegisterPartitionChange(PartitionChangeType.Move, 1, out var failureMessage);
			if (!result.HasValue)
			{
				throw new InvalidOperationException(failureMessage);
			}
			if (!partitionChangeController.PauseForRefactoring(out failureMessage))
			{
				throw new InvalidOperationException(failureMessage);
			}
			CrawlLog crawlLog = new CrawlLog(ssa);
			Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlLog.GetCrawlDatabaseInfo();
			List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(crawlDatabaseInfo.Values);
			RebalancerConfiguration config = new RebalancerConfiguration();
			Rebalancer rebalancer = new Rebalancer(ssa, config);
			List<PartitionMove> list = rebalancer.Delete(crawlDatabases, new List<Guid>(crawlDatabaseIDs), rebalanceAfterDelete);
			if (list.Count == 0)
			{
				partitionChangeController.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: false);
				return null;
			}
			partitionMoveStateAccessor = new PartitionMoveStateAccessor(ssa);
			partitionMoveStateAccessor.SetPartitionMoveStates(list);
			partitionChangeController.SetChangeState(PartitionChangeType.Move, 2);
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(921675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "PrepareCrawlStoresForDelete.MoveAllPartitionsFromCrawlDatabases: Refactoring start failed with exception: {0} ", ex.ToString());
			partitionMoveStateAccessor?.ClearPartitionMoveState();
			if (result.HasValue)
			{
				partitionChangeController.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: false);
			}
			throw;
		}
	}

	public TimeSpan TimeToCompletion(Guid changeID)
	{
		TimeSpan result = new TimeSpan(0L);
		if (!Completed(changeID))
		{
			PartitionChangeController partitionChangeController = new PartitionChangeController(ssa);
			PartitionChangeType changeType = partitionChangeController.GetChangeType();
			if (changeType != PartitionChangeType.Move)
			{
				return new TimeSpan(0L);
			}
			PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(ssa);
			List<PartitionMove> partitionMoveStates = partitionMoveStateAccessor.GetPartitionMoveStates();
			foreach (PartitionMove item in partitionMoveStates)
			{
				result += item.CurrentWorkItemStatus.TimeToCompletion;
			}
		}
		return result;
	}

	public bool Completed(Guid changeID)
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(ssa);
		Guid? changeID2 = partitionChangeController.GetChangeID();
		bool result = true;
		if (changeID2.HasValue && changeID2.Value == changeID)
		{
			result = false;
		}
		return result;
	}

	public DataTable GetPartitionMoveStates()
	{
		PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(ssa);
		List<PartitionMove> partitionMoveStates = partitionMoveStateAccessor.GetPartitionMoveStates();
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("SourceDatabaseID", typeof(Guid));
		dataTable.Columns.Add("DestinationDatabaseID", typeof(Guid));
		dataTable.Columns.Add("PartitionID", typeof(int));
		dataTable.Columns.Add("Location", typeof(string));
		dataTable.Columns.Add("WorkItemType", typeof(string));
		dataTable.Columns.Add("WorkItemState", typeof(string));
		dataTable.Columns.Add("TimeToCompletion", typeof(TimeSpan));
		dataTable.Columns.Add("PercentComplete", typeof(double));
		dataTable.Columns.Add("StatusMessage", typeof(string));
		dataTable.Columns.Add("AttemptNumber", typeof(int));
		foreach (PartitionMove item in partitionMoveStates)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["SourceDatabaseID"] = item.SourceDatabaseID;
			dataRow["DestinationDatabaseID"] = item.DestinationDatabaseID;
			dataRow["PartitionID"] = item.PartitionID;
			dataRow["Location"] = item.Location;
			dataRow["WorkItemType"] = item.CurrentWorkItemType;
			dataRow["WorkItemState"] = item.CurrentWorkItemStatus.State;
			dataRow["TimeToCompletion"] = item.CurrentWorkItemStatus.TimeToCompletion;
			dataRow["PercentProgress"] = item.CurrentWorkItemStatus.PercentProgress;
			dataRow["StatusMessage"] = item.CurrentWorkItemStatus.Message;
			dataRow["AttemptNumber"] = item.CurrentWorkItemStatus.AttemptNumber;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}
}
