using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class QuerySystemState
{
	private const int DefaultUlsHandle = 0;

	private static readonly LogContext log = new LogContext(typeof(QuerySystemState));

	private readonly List<CellStatus> pendingCellStatuses = new List<CellStatus>(0);

	private string nodeName;

	private string defaultIndexSystem;

	private readonly Dictionary<string, IIndexCellSelector> indexCellSelectors = new Dictionary<string, IIndexCellSelector>();

	private readonly Dictionary<string, IndexSystem> indexSystems = new Dictionary<string, IndexSystem>();

	private readonly Dictionary<string, RequestLoadMap> indexSystemRequestLoadMaps;

	private readonly Dictionary<string, IList<IIndexCell>> nodeIndexCells = new Dictionary<string, IList<IIndexCell>>();

	private readonly Dictionary<string, int> ulsHandles = new Dictionary<string, int>();

	private bool logMissingFragments;

	private string defaultFastServerIndexSystem;

	public ISchemaCatalog SchemaCatalog { get; private set; }

	public QuerySystemState()
	{
		indexSystemRequestLoadMaps = new Dictionary<string, RequestLoadMap>();
	}

	internal void Configure(ISchemaCatalog schemaCatalog, INodeLocal nodeLocal, QuerySystemState oldState)
	{
		SchemaCatalog = schemaCatalog;
		nodeName = nodeLocal.NodeProperties["Node.Name"] as string;
		logMissingFragments = oldState?.logMissingFragments ?? false;
		List<string> list = schemaCatalog.GetIndexSystems();
		defaultIndexSystem = list.FirstOrDefault();
		defaultFastServerIndexSystem = list.FirstOrDefault((string x) => !x.Equals(GetDefaultGraphServerIndexSystem()));
		foreach (string item in list)
		{
			ULS.SendTraceTag(2401175u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Configuring for index system: " + item, new object[0]));
			ITopology topology = schemaCatalog.GetTopology(item);
			IndexSystem indexSystem = new IndexSystem(item, topology);
			indexSystems.Add(item, indexSystem);
			indexCellSelectors.Add(item, new HashBasedSelector(indexSystem));
			bool flag = indexSystem.Cells.Count > 1 && indexSystemRequestLoadMaps != null;
			if (flag)
			{
				indexSystemRequestLoadMaps.Add(item, new RequestLoadMap());
			}
			ulsHandles.Add(item, ULS.PerfmonInstanceCreate((POIDBase)(object)POID.SearchCounterSet_Query, nodeName + "." + item));
			foreach (IIndexCell value in indexSystem.Cells.Values)
			{
				if (flag)
				{
					indexSystemRequestLoadMaps[item].AddCell(value);
				}
				if (!nodeIndexCells.ContainsKey(value.NodeName))
				{
					nodeIndexCells.Add(value.NodeName, new List<IIndexCell>());
				}
				nodeIndexCells[value.NodeName].Add(value);
			}
		}
		if (oldState == null)
		{
			return;
		}
		Dictionary<string, IndexSystem> dictionary = oldState.indexSystems;
		foreach (string key in dictionary.Keys)
		{
			if (!indexSystems.ContainsKey(key))
			{
				continue;
			}
			Dictionary<string, IIndexCell> cells = dictionary[key].Cells;
			Dictionary<string, IIndexCell> cells2 = indexSystems[key].Cells;
			foreach (string item2 in cells2.Keys.Intersect(cells.Keys))
			{
				cells2[item2].UpdateStateFrom(cells[item2]);
			}
		}
		UpdatePendingCellStatus(oldState);
		if (!logMissingFragments)
		{
			return;
		}
		foreach (KeyValuePair<string, IndexSystem> indexSystem2 in indexSystems)
		{
			indexSystem2.Value.InitiateMissingFragmentLogging();
		}
	}

	public void DeactivateCellsForNode(string node)
	{
		if (nodeIndexCells.ContainsKey(node))
		{
			ULS.SendTraceTag(6066845u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, log.Format("Deactivating cells on node {0}", new object[1] { node }));
			{
				foreach (IIndexCell item in nodeIndexCells[node])
				{
					if (log.IsVerboseEnabled())
					{
						ULS.SendTraceTag(6066846u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, log.Format("Deactivating cell {0}", new object[1] { item.Name }));
					}
					((IndexCell)item).Deactivate();
				}
				return;
			}
		}
		ULS.SendTraceTag(6066847u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, log.Format("Not able to reset state for node {0}. The service that triggered it is probably from an outdated schema.", new object[1] { node }));
	}

	private void UpdatePendingCellStatus(QuerySystemState oldState)
	{
		foreach (CellStatus pendingCellStatus in oldState.pendingCellStatuses)
		{
			GetIndexSystem(pendingCellStatus.IndexSystemName)?.UpdateCellStatus(pendingCellStatus);
		}
	}

	internal void UpdateCellStatus(CellStatus cellStatusUpdate)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(6066848u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, log.Format("Got status update for cell {0} in index system {1}. The new status is {2}.", new object[3] { cellStatusUpdate.IndexCellName, cellStatusUpdate.IndexSystemName, cellStatusUpdate.State }));
		bool flag = false;
		IndexSystem indexSystem = GetIndexSystem(cellStatusUpdate.IndexSystemName);
		if (indexSystem != null)
		{
			flag = indexSystem.UpdateCellStatus(cellStatusUpdate);
		}
		if (!flag)
		{
			ULS.SendTraceTag(6066849u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, log.Format("Update was unsuccesful. Adding to pending statuses.", new object[0]));
			pendingCellStatuses.Add(cellStatusUpdate);
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(6066850u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, log.Format("Update was successful.", new object[0]));
		}
	}

	internal IndexSystem GetIndexSystem(string indexSystemName)
	{
		indexCellSelectors.TryGetValue(indexSystemName, out var value);
		return value?.IndexSystem;
	}

	internal IList<IndexSystem> GetIndexSystems()
	{
		return indexSystems.Values.ToList();
	}

	internal string GetDefaultFastServerIndexSystem()
	{
		return defaultFastServerIndexSystem;
	}

	internal string GetDefaultGraphServerIndexSystem()
	{
		return IndexSystemGenerator.DefaultIndexSystemName(string.Empty, (IndexSystemIndexType)2);
	}

	internal IIndexCellSelector GetIndexCellSelector(string indexSystemName, string indexComponentName)
	{
		if (indexComponentName == null)
		{
			string text = indexSystemName ?? defaultIndexSystem;
			if (!indexCellSelectors.TryGetValue(text, out var value))
			{
				throw new ArgumentException("Index system " + text + " is unknown.");
			}
			return value;
		}
		string text2 = indexSystemName ?? defaultIndexSystem;
		if (!indexSystems.TryGetValue(text2, out var value2))
		{
			throw new ArgumentException("Index system " + text2 + " is unknown.");
		}
		return new SingleCellSelector(value2, indexComponentName);
	}

	internal RequestLoadMap GetRequestLoadMap(string indexSystemName)
	{
		if (indexSystemRequestLoadMaps == null)
		{
			return null;
		}
		string key = indexSystemName ?? defaultIndexSystem;
		indexSystemRequestLoadMaps.TryGetValue(key, out var value);
		return value;
	}

	internal int GetUlsHandle(string indexSystemName)
	{
		if (!ulsHandles.TryGetValue(indexSystemName, out var value))
		{
			return 0;
		}
		return value;
	}

	public void GenerationUpdated(string indexSystem, GenerationId generationId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		GetIndexSystem(indexSystem)?.SetLatestGeneration(generationId);
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(2401176u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Latest generation updated for index system {0}. {1} will be used for subsequent queries.", new object[2] { indexSystem, generationId }));
		}
	}

	internal void InitiateMissingFragmentLogging()
	{
		logMissingFragments = true;
		foreach (IndexSystem indexSystem in GetIndexSystems())
		{
			indexSystem.InitiateMissingFragmentLogging();
		}
	}
}
