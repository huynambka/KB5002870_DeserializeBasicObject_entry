using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchAnalytics.Analytics.Common;
using Microsoft.Ceres.SearchCore.Admin;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class AnalyticsStore : ISignalStore
{
	private SearchServiceApplication ssa;

	public string Name => "AnalyticsStore";

	public AnalyticsStore(SearchServiceApplication ssa)
	{
		this.ssa = ssa;
	}

	public ActorIdentifiers GetActorIds(long fromActorId)
	{
		return GetActorIds(fromActorId, long.MaxValue, 1000000);
	}

	public ActorIdentifiers GetActorIds(long fromActorId, long toActorId)
	{
		return GetActorIds(fromActorId, toActorId, int.MaxValue);
	}

	private ActorIdentifiers GetActorIds(long fromActorId, long toActorId, int actorCountCap)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (fromActorId > toActorId)
		{
			throw new ArgumentException("Should not be larger than toActorId", "fromActorId");
		}
		ActorIdentifiers val = new ActorIdentifiers();
		Dictionary<Guid, List<long>> dictionary = new Dictionary<Guid, List<long>>();
		List<Tuple<long, string, int>> list = AnalysisUtils.ReadContentTenantId("GraphIndexFeeder", "cachedEdgesById", fromActorId, toActorId, ssa);
		if (list.Count() > actorCountCap)
		{
			list = list.GetRange(0, actorCountCap);
		}
		foreach (Tuple<long, string, int> item3 in list)
		{
			long item = item3.Item1;
			string item2 = item3.Item2;
			if (item3.Item3 != 0 && !string.IsNullOrEmpty(item2.Trim()))
			{
				Guid key = Guid.Parse(item3.Item2);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<long>();
				}
				dictionary[key].Add(item);
			}
		}
		foreach (KeyValuePair<Guid, List<long>> item4 in dictionary)
		{
			val.Ids[item4.Key] = item4.Value.ToArray();
		}
		val.LastId = ((!list.Any()) ? long.MaxValue : list.Last().Item1);
		return val;
	}
}
