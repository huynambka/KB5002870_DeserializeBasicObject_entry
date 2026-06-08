using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal class GraphResultMerger
{
	public static List<Edge> AndWith(List<List<Edge>> graphResults)
	{
		List<Edge> list = null;
		foreach (List<Edge> graphResult in graphResults)
		{
			list = ((list != null) ? AndTwo(list, graphResult) : graphResult);
		}
		return list;
	}

	public static List<Edge> OrWith(List<List<Edge>> graphResults)
	{
		List<Edge> list = null;
		foreach (List<Edge> graphResult in graphResults)
		{
			list = ((list != null) ? OrTwo(list, graphResult) : graphResult);
		}
		return list;
	}

	private static List<Edge> OrTwo(List<Edge> oneRes, List<Edge> twoRes)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		int i = 0;
		int j = 0;
		int count = oneRes.Count;
		int count2 = twoRes.Count;
		List<Edge> list = new List<Edge>();
		while (i < count && j < count2)
		{
			Edge val = oneRes[i];
			long objectId = ((Edge)(ref val)).ObjectId;
			Edge val2 = twoRes[j];
			if (objectId < ((Edge)(ref val2)).ObjectId)
			{
				list.Add(oneRes[i]);
				i++;
				continue;
			}
			Edge val3 = oneRes[i];
			long objectId2 = ((Edge)(ref val3)).ObjectId;
			Edge val4 = twoRes[j];
			if (objectId2 > ((Edge)(ref val4)).ObjectId)
			{
				list.Add(twoRes[j]);
				j++;
				continue;
			}
			list.Add(oneRes[i]);
			list.Add(twoRes[j]);
			i++;
			j++;
		}
		if (i == count)
		{
			for (; j < count2; j++)
			{
				list.Add(twoRes[j]);
			}
		}
		if (j == count2)
		{
			for (; i < count; i++)
			{
				list.Add(oneRes[i]);
			}
		}
		return list;
	}

	private static List<Edge> AndTwo(List<Edge> oneRes, List<Edge> twoRes)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		int count = oneRes.Count;
		int count2 = twoRes.Count;
		List<Edge> list = new List<Edge>();
		while (num < count && num2 < count2)
		{
			Edge val = oneRes[num];
			long objectId = ((Edge)(ref val)).ObjectId;
			Edge val2 = twoRes[num2];
			if (objectId < ((Edge)(ref val2)).ObjectId)
			{
				num++;
				continue;
			}
			Edge val3 = oneRes[num];
			long objectId2 = ((Edge)(ref val3)).ObjectId;
			Edge val4 = twoRes[num2];
			if (objectId2 > ((Edge)(ref val4)).ObjectId)
			{
				num2++;
				continue;
			}
			list.Add(oneRes[num]);
			list.Add(twoRes[num2]);
			while (num + 1 < count)
			{
				Edge val5 = oneRes[num];
				long objectId3 = ((Edge)(ref val5)).ObjectId;
				Edge val6 = oneRes[num + 1];
				if (objectId3 == ((Edge)(ref val6)).ObjectId)
				{
					num++;
					list.Add(oneRes[num]);
					continue;
				}
				break;
			}
			while (num2 + 1 < count2)
			{
				Edge val7 = twoRes[num2];
				long objectId4 = ((Edge)(ref val7)).ObjectId;
				Edge val8 = twoRes[num2 + 1];
				if (objectId4 != ((Edge)(ref val8)).ObjectId)
				{
					break;
				}
				num2++;
				list.Add(twoRes[num2]);
			}
			num++;
			num2++;
		}
		return list;
	}
}
