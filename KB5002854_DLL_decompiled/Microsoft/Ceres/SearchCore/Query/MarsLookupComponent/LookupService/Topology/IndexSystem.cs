using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

internal class IndexSystem
{
	private sealed class FragmentMutex
	{
	}

	private readonly FragmentMutex fragmentMutex = new FragmentMutex();

	private readonly LogContext log;

	private List<IIndexFragment> fragments;

	private long lostFragmentTimeStamp;

	private bool logMissingFragments;

	public GenerationId LatestGeneration { get; private set; }

	public string Name { get; private set; }

	public int FragmentCount => Fragments.Count;

	public List<IIndexFragment> Fragments
	{
		get
		{
			return fragments;
		}
		private set
		{
			Interlocked.Exchange(ref fragments, value);
		}
	}

	public Dictionary<string, IIndexCell> Cells { get; private set; }

	public ITopology Topology { get; private set; }

	private void RegisterMissingFragment()
	{
		lock (fragmentMutex)
		{
			if (lostFragmentTimeStamp == 0)
			{
				lostFragmentTimeStamp = TimingUtils.TimeStamp();
			}
		}
	}

	private void RegisterAllFragmentsReset()
	{
		lock (fragmentMutex)
		{
			lostFragmentTimeStamp = 0L;
		}
	}

	internal void CheckStatus()
	{
		if (!logMissingFragments)
		{
			return;
		}
		lock (fragmentMutex)
		{
			if (lostFragmentTimeStamp <= 0 || TimingUtils.MillisecondsSince(lostFragmentTimeStamp) <= 180000)
			{
				return;
			}
			List<IIndexFragment> list = Fragments.Where((IIndexFragment f) => f.ActiveCount() == 0).ToList();
			if (list.Count > 0)
			{
				ULS.SendMappedEventTag(2414735u, (ULSEventBase)(object)ULSEvent.eventSearch_QueryMissingIndexPartition, new object[2]
				{
					ULS.LogSourceName,
					ToStringUtils.ConcatenateToString<string>(list.Select((IIndexFragment f) => f.ToString()))
				});
				lostFragmentTimeStamp = -1L;
			}
		}
	}

	private void Initialize(string name, ITopology topology)
	{
		Name = name;
		Cells = new Dictionary<string, IIndexCell>(4);
		Fragments = new List<IIndexFragment>(2);
		Topology = topology;
		foreach (string item in topology.AllCells())
		{
			string nodeName = topology.NodeFromCell(item);
			IndexCell value = new IndexCell(item, nodeName, name);
			Cells.Add(item, value);
		}
	}

	public IndexSystem(string name, ITopology topology)
	{
		log = LoggingUtils.GetLogger(GetType(), name, (string)null);
		Initialize(name, topology);
		lock (fragmentMutex)
		{
			List<IIndexFragment> list = new List<IIndexFragment>();
			foreach (string item in topology.Fragments())
			{
				IEnumerable<IIndexCell> source = from s in topology.CellsInFragment(item)
					select Cells[s];
				list.Add(new IndexFragment(item, source.ToList()));
			}
			Fragments = list;
		}
	}

	internal IndexSystem(string name, ITopology topology, List<IIndexFragment> fragments)
	{
		log = LoggingUtils.GetLogger(GetType(), name, (string)null);
		Initialize(name, topology);
		lock (fragmentMutex)
		{
			Fragments = fragments;
		}
	}

	public void SetLatestGeneration(GenerationId latest)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		LatestGeneration = latest;
	}

	public bool UpdateCellStatus(CellStatus cellStatusUpdate)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		Cells.TryGetValue(cellStatusUpdate.IndexCellName, out var value);
		if (!(value is IndexCell indexCell))
		{
			return false;
		}
		if ((int)cellStatusUpdate.State == 0)
		{
			indexCell.Activate();
			ULS.SendTraceTag(2401245u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Cell: {0} in indexSystem: {1},  is now activated.", new object[2] { cellStatusUpdate.IndexCellName, Name }));
			LogFragmentsAvailability(indexCell, isAvailable: true);
		}
		else if ((int)cellStatusUpdate.State == 1)
		{
			bool isAvailable = indexCell.IsAvailable;
			if (isAvailable)
			{
				indexCell.Deactivate();
			}
			ULS.SendTraceTag(2401246u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Cell: {0} in indexSystem: {1}, is now deactivated due to being marked as unavailable.", new object[2] { cellStatusUpdate.IndexCellName, Name }));
			if (isAvailable)
			{
				LogFragmentsAvailability(indexCell, isAvailable: false);
			}
		}
		else
		{
			ULS.SendTraceTag(2401248u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Cell: {0} in indexSystem: {1}, is not deactivated, wrong instance retracted.", new object[2] { cellStatusUpdate.IndexCellName, Name }));
		}
		return true;
	}

	internal void InitiateMissingFragmentLogging()
	{
		logMissingFragments = true;
		DoLogFragmentsAvailability();
	}

	private void LogFragmentsAvailability(IndexCell cell, bool isAvailable)
	{
		if (logMissingFragments && ((isAvailable && cell.Fragment.ActiveCount() == 1) || (!isAvailable && cell.Fragment.ActiveCount() == 0)))
		{
			DoLogFragmentsAvailability();
		}
	}

	private void DoLogFragmentsAvailability()
	{
		List<IIndexFragment> list = Fragments.Where((IIndexFragment f) => f.ActiveCount() == 0).ToList();
		if (list.Count == 0)
		{
			ULS.SendMappedEventTag(2414734u, (ULSEventBase)(object)ULSEvent.eventSearch_QueryMissingIndexPartitionReset, new object[2]
			{
				ULS.LogSourceName,
				Name
			});
			RegisterAllFragmentsReset();
		}
		else
		{
			ULS.SendTraceTag(3440973u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, ToStringUtils.ConcatenateToString<string>(list.Select((IIndexFragment f) => f.ToString())));
			RegisterMissingFragment();
		}
	}
}
