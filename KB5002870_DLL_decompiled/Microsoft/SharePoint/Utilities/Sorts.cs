using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal static class Sorts
{
	internal static List<T> MergeSort<T>(List<T> input, IComparer<T> comparer)
	{
		List<T> list = new List<T>();
		if (input.Count == 0)
		{
			return list;
		}
		if (input.Count == 1)
		{
			list.Add(input[0]);
			return list;
		}
		List<T> range = input.GetRange(0, input.Count / 2);
		List<T> range2 = input.GetRange(input.Count / 2, input.Count - input.Count / 2);
		range = MergeSort(range, comparer);
		range2 = MergeSort(range2, comparer);
		Merge(range, range2, list, comparer);
		return list;
	}

	internal static List<T> MergeSort<T>(List<T> input) where T : IComparable
	{
		List<T> list = new List<T>();
		if (input.Count == 0)
		{
			return list;
		}
		if (input.Count == 1)
		{
			list.Add(input[0]);
			return list;
		}
		List<T> range = input.GetRange(0, input.Count / 2);
		List<T> range2 = input.GetRange(input.Count / 2, input.Count - input.Count / 2);
		range = MergeSort(range);
		range2 = MergeSort(range2);
		Merge(range, range2, list);
		return list;
	}

	private static void Merge<T>(List<T> lhs, List<T> rhs, List<T> output, IComparer<T> comparer)
	{
		int num = 0;
		int num2 = 0;
		while (num < lhs.Count && num2 < rhs.Count)
		{
			if (comparer.Compare(lhs[num], rhs[num2]) <= 0)
			{
				output.Add(lhs[num++]);
			}
			else
			{
				output.Add(rhs[num2++]);
			}
		}
		while (num < lhs.Count)
		{
			output.Add(lhs[num++]);
		}
		while (num2 < rhs.Count)
		{
			output.Add(rhs[num2++]);
		}
	}

	private static void Merge<T>(List<T> lhs, List<T> rhs, List<T> output) where T : IComparable
	{
		int num = 0;
		int num2 = 0;
		while (num < lhs.Count && num2 < rhs.Count)
		{
			if (lhs[num].CompareTo(rhs[num2]) <= 0)
			{
				output.Add(lhs[num++]);
			}
			else
			{
				output.Add(rhs[num2++]);
			}
		}
		while (num < lhs.Count)
		{
			output.Add(lhs[num++]);
		}
		while (num2 < rhs.Count)
		{
			output.Add(rhs[num2++]);
		}
	}
}
