using System;
using System.Collections.Generic;
using System.Linq;
using BihConsumerInterop;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal class RandomSelector : IndexCellSelectorBase
{
	internal static class RandomGenerator
	{
		private static readonly object mutex = new object();

		private static readonly Random seedGenerator = new Random();

		[ThreadStatic]
		private static Random threadStaticRandom;

		public static int Next(int max)
		{
			if (threadStaticRandom == null)
			{
				int seed;
				lock (mutex)
				{
					seed = seedGenerator.Next();
				}
				threadStaticRandom = new Random(seed);
			}
			return threadStaticRandom.Next(max);
		}
	}

	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "RandomSelector");

	public RandomSelector(IndexSystem system)
		: base(system)
	{
	}

	protected internal override IIndexCellSelection DoSelect(string routingId, List<IIndexFragment> fragments, RequestLoadSummary loadSummary, bool allowPartialResults, out bool isPartial)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		isPartial = false;
		List<IIndexCell> list = new List<IIndexCell>(fragments.Count);
		List<IIndexCell> list2 = ((loadSummary == null) ? null : new List<IIndexCell>());
		foreach (IndexFragment fragment in fragments)
		{
			List<IIndexCell> list3 = fragment.GetIndexCells();
			if (loadSummary != null)
			{
				List<IIndexCell> list4 = list3.Where(loadSummary.IsLightlyLoaded).ToList();
				if (list4.Any())
				{
					list2.AddRange(list3.Except(list4));
					list3 = list4;
				}
			}
			BehaviorPointData behaviorPointData = bihConsumerObject.BehaveAndGetData("RandomSelector::DoSelect");
			if (behaviorPointData != null && string.Equals(behaviorPointData.String, "nullIndexCell", StringComparison.InvariantCultureIgnoreCase))
			{
				list3 = new List<IIndexCell>();
			}
			if (list3.Count == 0)
			{
				if (!allowPartialResults)
				{
					Events.SendIndexCellNotAvailableEvent();
					base.IndexSystem.CheckStatus();
					throw new EvaluationException("Cannot plan query for index system " + base.IndexSystem.Name + ". " + fragment.GetNoAvailableCellsString());
				}
				isPartial = true;
			}
			else
			{
				list.AddRange(SelectCell(list3, fragment));
			}
		}
		if (fragments.Any() && !list.Any())
		{
			if (!allowPartialResults)
			{
				throw new EvaluationException("Cannot plan partial query for index system " + base.IndexSystem.Name + ". " + ToStringUtils.ConcatenateToString<string>(fragments.Select((IIndexFragment f) => f.GetNoAvailableCellsString())));
			}
			isPartial = true;
			ULS.SendTraceTag(20321298u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "There are no cells available, all cells are in failed state. AllowPartialPartial results is set");
		}
		if (list2 != null && list2.Any())
		{
			ULS.SendTraceTag(7439813u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Removed high load cells from random cell selection: {0}", new object[1] { string.Join(",", list2.Select((IIndexCell v) => v.Name)) });
		}
		return new IndexCellSelection(list, SelectFailover);
	}

	private IIndexCell SelectFailover(IIndexFragment fragment, params IIndexCell[] exclude)
	{
		List<IIndexCell> list = fragment.GetIndexCells().Except(exclude).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return SelectCell(list, fragment).FirstOrDefault();
	}

	private IEnumerable<IIndexCell> SelectCell(List<IIndexCell> indexCells, IIndexFragment fragment)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		int count = indexCells.Count;
		int num = count * 3;
		int num2 = 0;
		IIndexCell indexCell;
		do
		{
			indexCell = indexCells[RandomGenerator.Next(count)];
			num2++;
		}
		while (!indexCell.IsAvailable && num2 <= num);
		if (indexCell.IsAvailable)
		{
			List<IIndexCell> list = new List<IIndexCell>();
			list.Add(indexCell);
			return list;
		}
		if (indexCells.All((IIndexCell cell) => !cell.IsAvailable))
		{
			base.IndexSystem.CheckStatus();
			throw new EvaluationException("Cannot plan query for index system " + base.IndexSystem.Name + ". One or more index fragments has no available index cells.");
		}
		return SelectCell(indexCells, fragment);
	}
}
