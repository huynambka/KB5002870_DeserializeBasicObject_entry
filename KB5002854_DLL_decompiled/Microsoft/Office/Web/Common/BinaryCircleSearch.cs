using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

internal class BinaryCircleSearch : ICircleSearch
{
	public string FindClosestCircleNode(List<StringConsistentHasher.ListEntry> circle, ulong hash)
	{
		checked
		{
			if (hash < circle[0].Key)
			{
				return circle[circle.Count - 1].Bucket;
			}
			int index = IterateBinarySearchOnCircle(circle, 0, circle.Count - 1, hash);
			return circle[index].Bucket;
		}
	}

	private static int IterateBinarySearchOnCircle(List<StringConsistentHasher.ListEntry> circle, int startIndex, int endIndex, ulong targetValue)
	{
		if (endIndex == startIndex)
		{
			return startIndex;
		}
		checked
		{
			if (endIndex == startIndex + 1)
			{
				if (circle[endIndex].Key <= targetValue)
				{
					return endIndex;
				}
				return startIndex;
			}
			int num = startIndex + (endIndex - startIndex >> 1);
			if (circle[num].Key > targetValue)
			{
				return IterateBinarySearchOnCircle(circle, startIndex, num, targetValue);
			}
			return IterateBinarySearchOnCircle(circle, num, endIndex, targetValue);
		}
	}
}
