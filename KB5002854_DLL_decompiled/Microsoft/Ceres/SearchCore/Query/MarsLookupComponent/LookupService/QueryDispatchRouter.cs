using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class QueryDispatchRouter : IQueryDispatchRouter
{
	internal sealed class IndexSystemCell : IIndexCell
	{
		private bool isAvailable = true;

		private readonly object stateMutex = new object();

		private Exception failureException;

		public IIndexFragment Fragment { get; set; }

		public string Name { get; private set; }

		public string NodeName { get; private set; }

		public bool IsAvailable
		{
			get
			{
				lock (stateMutex)
				{
					return isAvailable;
				}
			}
		}

		public int Index { get; private set; }

		public string IndexSystemName { get; private set; }

		public IndexSystemCell(string name, string nodeName, string indexSystem)
		{
			Name = name;
			NodeName = nodeName;
			IndexSystemName = indexSystem;
		}

		public void UpdateStateFrom(IIndexCell other)
		{
			throw new NotImplementedException();
		}

		private bool Equals(IndexSystemCell other)
		{
			if (string.Equals(NodeName, other.NodeName) && string.Equals(IndexSystemName, other.IndexSystemName))
			{
				return string.Equals(Name, other.Name);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (object.ReferenceEquals(null, obj))
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj is IndexSystemCell)
			{
				return Equals((IndexSystemCell)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = ((NodeName != null) ? NodeName.GetHashCode() : 0);
			num = (num * 397) ^ ((IndexSystemName != null) ? IndexSystemName.GetHashCode() : 0);
			return (num * 397) ^ ((Name != null) ? Name.GetHashCode() : 0);
		}

		public override string ToString()
		{
			return "[" + IndexSystemName + ", node: " + NodeName + "]";
		}

		public void CellUnavailableString(StringBuilder sb)
		{
			Exception ex = null;
			bool flag;
			lock (stateMutex)
			{
				flag = isAvailable;
				ex = failureException;
			}
			sb.Append("[");
			sb.Append(IndexSystemName);
			sb.Append(" on node ");
			sb.Append(NodeName);
			sb.Append(": ");
			if (!flag)
			{
				string value = ((ex != null) ? Logs.ExceptionInfo(ex) : "unknown reason");
				sb.Append("Cell status is set to 'not available' ('").Append(value).Append("')");
			}
			else
			{
				sb.Append("Internal inconsistency: cell status is set to 'available'");
			}
			sb.Append("]");
		}

		public bool SetFailed(Exception failCause)
		{
			lock (stateMutex)
			{
				if (isAvailable)
				{
					isAvailable = false;
					failureException = failCause;
					return true;
				}
			}
			return false;
		}

		public void SetAvailable()
		{
			lock (stateMutex)
			{
				isAvailable = true;
				failureException = null;
			}
		}
	}

	private sealed class IndexSystemFragment : IIndexFragment
	{
		private readonly string name;

		private readonly ConcurrentDictionary<string, IIndexCell> cellMap = new ConcurrentDictionary<string, IIndexCell>();

		private readonly object cellsMutex = new object();

		private List<IIndexCell> cells;

		public string Name => name;

		public int Count
		{
			get
			{
				lock (cellsMutex)
				{
					return cells.Count;
				}
			}
		}

		public int RelativeSize { get; set; }

		public IndexSystemFragment(string name)
		{
			this.name = name;
			cells = new List<IIndexCell>();
			RelativeSize = 1;
		}

		public IList<IIndexCell> GetCells()
		{
			lock (cellsMutex)
			{
				return cells;
			}
		}

		public List<IIndexCell> GetIndexCells()
		{
			List<IIndexCell> list;
			lock (cellsMutex)
			{
				list = cells;
			}
			if (CountActiveCells(list) != list.Count)
			{
				return new List<IIndexCell>(list.Where((IIndexCell c) => c.IsAvailable));
			}
			return list;
		}

		public int ActiveCount()
		{
			List<IIndexCell> indexCells;
			lock (cellsMutex)
			{
				indexCells = cells;
			}
			return CountActiveCells(indexCells);
		}

		private int CountActiveCells(List<IIndexCell> indexCells)
		{
			int num = 0;
			for (int i = 0; i < Count; i++)
			{
				if (indexCells[i].IsAvailable)
				{
					num++;
				}
			}
			return num;
		}

		public string GetNoAvailableCellsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Index fragment '");
			stringBuilder.Append(name);
			stringBuilder.Append("' has no available cells. ");
			stringBuilder.Append("Cell statuses: ");
			foreach (IIndexCell item in cells.OrderBy((IIndexCell cell) => cell.Name))
			{
				IndexSystemCell indexSystemCell = (IndexSystemCell)item;
				indexSystemCell.CellUnavailableString(stringBuilder);
			}
			return stringBuilder.ToString();
		}

		public override string ToString()
		{
			return name;
		}

		public void UpdateCells(IList<string> endpoints, RequestLoadMap loadMap)
		{
			bool flag = false;
			foreach (string endpoint in endpoints)
			{
				if (!cellMap.ContainsKey(endpoint))
				{
					IndexSystemCell indexSystemCell = new IndexSystemCell(FormatIndexSystemCellName(endpoint), endpoint, name);
					indexSystemCell.Fragment = this;
					IndexSystemCell indexSystemCell2 = indexSystemCell;
					if (cellMap.TryAdd(endpoint, indexSystemCell2))
					{
						loadMap.AddCell(indexSystemCell2);
						flag = true;
					}
				}
			}
			if (!flag && endpoints.Count == cellMap.Count)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(endpoints);
			foreach (KeyValuePair<string, IIndexCell> item in new List<KeyValuePair<string, IIndexCell>>(cellMap))
			{
				if (!hashSet.Contains(item.Key) && cellMap.TryRemove(item.Key, out var value))
				{
					loadMap.RemoveCell(value);
				}
			}
			lock (cellsMutex)
			{
				cells = new List<IIndexCell>(cellMap.Values);
			}
		}

		private string FormatIndexSystemCellName(string endpoint)
		{
			if (string.IsNullOrEmpty(endpoint))
			{
				return name;
			}
			string[] array = endpoint.Split('/');
			if (array.Length != 6)
			{
				return name;
			}
			return $"{name}:{array[2]}_{array[4]}";
		}
	}

	private readonly LogContext log = new LogContext(typeof(QueryDispatchRouter));

	private readonly ConcurrentDictionary<string, IndexSystemFragment> fragments = new ConcurrentDictionary<string, IndexSystemFragment>();

	public IIndexCellSelection LookupIndexSystemSources(Guid tenantId, IList<ConstellationInfo> targets, string indexScope, RequestLoadMap loadMap)
	{
		if (loadMap == null)
		{
			throw new ArgumentNullException("loadMap");
		}
		List<IIndexCell> list = new List<IIndexCell>();
		if (targets != null)
		{
			RequestLoadSummary loadSummary = null;
			if (loadMap.GetCells().Any())
			{
				loadSummary = loadMap.Summarize();
				ULS.SendTraceTag(9196368u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Request load map: {0}", new object[1] { (loadSummary == null) ? "<null>" : loadSummary.ToString() }));
			}
			foreach (ConstellationInfo target in targets)
			{
				IndexSystemFragment andUpdateIndexFragment = GetAndUpdateIndexFragment(target, loadMap);
				if (!target.Endpoints.Any())
				{
					continue;
				}
				List<IIndexCell> list2 = andUpdateIndexFragment.GetIndexCells();
				if (loadSummary != null)
				{
					List<IIndexCell> list3 = list2.Where((IIndexCell x) => loadSummary.IsLightlyLoaded(x)).ToList();
					if (list3.Count > 0)
					{
						list2 = list3;
					}
				}
				int index = RandomSelector.RandomGenerator.Next(list2.Count);
				list.Add(list2[index]);
			}
		}
		return new IndexCellSelection(list, (IIndexFragment fragment, IIndexCell[] excluded) => SelectFailoverCell(fragment, excluded, loadMap));
	}

	private IndexSystemFragment GetAndUpdateIndexFragment(ConstellationInfo target, RequestLoadMap loadMap)
	{
		IndexSystemFragment orAdd = fragments.GetOrAdd(target.Name, new IndexSystemFragment(target.Name));
		orAdd.UpdateCells(target.Endpoints, loadMap);
		orAdd.RelativeSize = target.RelativeSize;
		return orAdd;
	}

	private IIndexCell SelectFailoverCell(IIndexFragment fragement, IIndexCell[] excludedCells, RequestLoadMap loadMap)
	{
		return fragement.GetIndexCells().Except(excludedCells).FirstOrDefault();
	}
}
