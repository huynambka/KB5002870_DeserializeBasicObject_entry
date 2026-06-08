using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002451 RID: 9297
	internal static class Sorts
	{
		// Token: 0x06016E06 RID: 93702 RVA: 0x008BCAD8 File Offset: 0x008BACD8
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
			List<T> list2 = input.GetRange(0, input.Count / 2);
			List<T> list3 = input.GetRange(input.Count / 2, input.Count - input.Count / 2);
			list2 = Sorts.MergeSort<T>(list2, comparer);
			list3 = Sorts.MergeSort<T>(list3, comparer);
			Sorts.Merge<T>(list2, list3, list, comparer);
			return list;
		}

		// Token: 0x06016E07 RID: 93703 RVA: 0x008BCB58 File Offset: 0x008BAD58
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
			List<T> list2 = input.GetRange(0, input.Count / 2);
			List<T> list3 = input.GetRange(input.Count / 2, input.Count - input.Count / 2);
			list2 = Sorts.MergeSort<T>(list2);
			list3 = Sorts.MergeSort<T>(list3);
			Sorts.Merge<T>(list2, list3, list);
			return list;
		}

		// Token: 0x06016E08 RID: 93704 RVA: 0x008BCBD4 File Offset: 0x008BADD4
		private static void Merge<T>(List<T> lhs, List<T> rhs, List<T> output, IComparer<T> comparer)
		{
			int i = 0;
			int j = 0;
			while (i < lhs.Count)
			{
				if (j >= rhs.Count)
				{
					break;
				}
				if (comparer.Compare(lhs[i], rhs[j]) <= 0)
				{
					output.Add(lhs[i++]);
				}
				else
				{
					output.Add(rhs[j++]);
				}
			}
			while (i < lhs.Count)
			{
				output.Add(lhs[i++]);
			}
			while (j < rhs.Count)
			{
				output.Add(rhs[j++]);
			}
		}

		// Token: 0x06016E09 RID: 93705 RVA: 0x008BCC6C File Offset: 0x008BAE6C
		private static void Merge<T>(List<T> lhs, List<T> rhs, List<T> output) where T : IComparable
		{
			int i = 0;
			int j = 0;
			while (i < lhs.Count)
			{
				if (j >= rhs.Count)
				{
					break;
				}
				T t = lhs[i];
				if (t.CompareTo(rhs[j]) <= 0)
				{
					output.Add(lhs[i++]);
				}
				else
				{
					output.Add(rhs[j++]);
				}
			}
			while (i < lhs.Count)
			{
				output.Add(lhs[i++]);
			}
			while (j < rhs.Count)
			{
				output.Add(rhs[j++]);
			}
		}
	}
}
