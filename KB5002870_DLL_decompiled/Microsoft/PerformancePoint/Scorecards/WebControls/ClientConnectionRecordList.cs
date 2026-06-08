using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public static class ClientConnectionRecordList
{
	public static List<string> UniqueConsumerConnectionPointIds(List<ClientConnectionRecord> list)
	{
		List<string> list2 = new List<string>();
		foreach (ClientConnectionRecord record in list)
		{
			Predicate<string> match = (string id) => id == record.ConsumerConnectionPointId;
			if (list2.Find(match) == null)
			{
				list2.Add(record.ConsumerConnectionPointId);
			}
		}
		return list2;
	}
}
