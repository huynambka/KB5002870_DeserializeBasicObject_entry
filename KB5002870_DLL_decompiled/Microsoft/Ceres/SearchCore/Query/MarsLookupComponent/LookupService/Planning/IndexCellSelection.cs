using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal class IndexCellSelection : IIndexCellSelection
{
	private readonly LogContext log = new LogContext(typeof(IndexCellSelection));

	private readonly Func<IIndexFragment, IIndexCell[], IIndexCell> failoverCell;

	private Lazy<ConcurrentDictionary<IIndexCell, int>> failed = new Lazy<ConcurrentDictionary<IIndexCell, int>>(() => new ConcurrentDictionary<IIndexCell, int>(1, 1));

	public IList<IIndexCell> Cells { get; private set; }

	public int ActiveCellsCount { get; private set; }

	public IndexCellSelection(IList<IIndexCell> cells, Func<IIndexFragment, IIndexCell[], IIndexCell> failoverCell = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.failoverCell = failoverCell;
		Cells = cells;
		ActiveCellsCount = cells.Count;
	}

	public void Release()
	{
	}

	public IIndexCell GetFailoverCell(IIndexCell cell)
	{
		if (failoverCell == null)
		{
			return null;
		}
		IIndexFragment fragment = cell.Fragment;
		failed.Value.TryAdd(cell, 1);
		IEnumerable<IIndexCell> source = failed.Value.Keys.Where((IIndexCell c) => c.Fragment == fragment);
		return failoverCell(cell.Fragment, source.ToArray());
	}

	public bool HasFailoverCell(IIndexCell cell, IndexNodeQueryServices services, RequestLoadMap loadMap)
	{
		RequestLoadSummary requestLoadSummary = loadMap?.Summarize();
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6066851u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, log.Format("Checking whether cell has failover.", new object[0]));
		}
		if (failoverCell == null)
		{
			return false;
		}
		IIndexFragment fragment = cell.Fragment;
		List<IIndexCell> list = new List<IIndexCell>();
		list.Add(cell);
		List<IIndexCell> list2 = list;
		list2.AddRange(failed.Value.Keys.Where((IIndexCell c) => c.Fragment == fragment));
		list2.AddRange(from c in fragment.GetCells()
			where c.IsAvailable && !services.HasLookupService(c.NodeName)
			select c);
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6066880u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "The excluded ones are {0}", new object[1] { string.Join(",", list2.Select((IIndexCell v) => v.Name)) });
		}
		List<IIndexCell> source = (from c in fragment.GetCells()
			where c.IsAvailable
			select c).Except(list2).ToList();
		if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6066881u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "The remaining ones are {0}", new object[1] { string.Join(",", source.Select((IIndexCell v) => v.Name)) });
		}
		if (requestLoadSummary != null && source.Any() && !source.Any(requestLoadSummary.IsLightlyLoaded))
		{
			ULS.SendTraceTag(7439811u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Avoiding failover because of high load on cells: {0}", new object[1] { string.Join(",", source.Select((IIndexCell v) => v.Name)) });
			return false;
		}
		return source.Any();
	}
}
