using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal class HashBasedSelector : IndexCellSelectorBase
{
	private const uint Prime = 3628273133u;

	private readonly RandomSelector backupSelector;

	public HashBasedSelector(IndexSystem indexSystem)
		: base(indexSystem)
	{
		backupSelector = new RandomSelector(indexSystem);
	}

	protected internal override IIndexCellSelection DoSelect(string routingId, List<IIndexFragment> fragments, RequestLoadSummary loadSummary, bool allowPartialResults, out bool isPartial)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		isPartial = false;
		if (string.IsNullOrEmpty(routingId))
		{
			return backupSelector.DoSelect(routingId, fragments, loadSummary, allowPartialResults, out isPartial);
		}
		List<IIndexCell> list = ((loadSummary == null) ? null : new List<IIndexCell>());
		uint hash = Hash(routingId);
		List<IIndexFragment> list2 = fragments.Where((IIndexFragment f) => f.GetIndexCells().Count > 0).ToList();
		if (list2.Count < fragments.Count)
		{
			if (!allowPartialResults)
			{
				throw new EvaluationException("Cannot plan partial query for index system " + base.IndexSystem.Name + ". " + ToStringUtils.ConcatenateToString<string>(fragments.Select((IIndexFragment f) => f.GetNoAvailableCellsString())));
			}
			isPartial = true;
		}
		List<IIndexCell> list3 = new List<IIndexCell>();
		foreach (IIndexFragment item in list2)
		{
			List<IIndexCell> list4 = item.GetIndexCells();
			if (loadSummary != null)
			{
				List<IIndexCell> list5 = list4.Where(loadSummary.IsLightlyLoaded).ToList();
				if (list5.Any())
				{
					list.AddRange(list4.Except(list5));
					list4 = list5;
				}
			}
			list3.AddRange(SelectCellFromFragment(list4, item, hash));
		}
		if (list != null && list.Any())
		{
			ULS.SendTraceTag(7439810u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Removed high load cells from hash based cell selection: {0}", new object[1] { string.Join(",", list.Select((IIndexCell v) => v.Name)) });
		}
		return new IndexCellSelection(list3, (IIndexFragment frag, IIndexCell[] excluded) => SelectFailover(frag, hash, excluded));
	}

	private IEnumerable<IIndexCell> SelectCellFromFragment(List<IIndexCell> cells, IIndexFragment indexFragment, uint hash)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (cells.Count == 0)
		{
			base.IndexSystem.CheckStatus();
			throw new EvaluationException("Cannot plan query for index system " + base.IndexSystem.Name + ". " + indexFragment.GetNoAvailableCellsString());
		}
		List<IIndexCell> list = new List<IIndexCell>();
		if (cells.Count == 1)
		{
			list.Add(cells[0]);
		}
		else
		{
			uint count = (uint)indexFragment.Count;
			IndexCell[] array = new IndexCell[count];
			foreach (IndexCell cell in cells)
			{
				array[cell.Index] = cell;
			}
			uint num = hash;
			uint num2 = num % count;
			while (array[num2] == null)
			{
				num = SecondaryHash(num);
				num2 = num % count;
			}
			list.Add(array[num2]);
		}
		return list;
	}

	private IIndexCell SelectFailover(IIndexFragment fragment, uint hash, params IIndexCell[] exclude)
	{
		List<IIndexCell> list = fragment.GetIndexCells().Except(exclude).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return SelectCellFromFragment(list, fragment, hash).FirstOrDefault();
	}

	internal static uint Hash(string id)
	{
		uint num = 3628273133u;
		for (int i = 0; i < id.Length; i++)
		{
			num = (uint)((int)(num + id[i]) * -666694163) + (num >> 16);
		}
		return num;
	}

	private static uint SecondaryHash(uint oldHash)
	{
		return (uint)((int)(oldHash + 13) * -666694163) + (oldHash >> 16);
	}
}
