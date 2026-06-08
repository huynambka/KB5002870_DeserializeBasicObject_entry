using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public static class CrawlDBStoreUtils
{
	public static IEnumerable<CrawlDBEntry> IntersectWith(this ICrawlDBStore x, IContentStore y, out long count)
	{
		List<CrawlDBEntry> list = new List<CrawlDBEntry>();
		long[] array = null;
		int num = 0;
		bool flag = false;
		count = 0L;
		foreach (CrawlDBEntry allEntry in x.GetAllEntries())
		{
			count++;
			if (flag || allEntry.DocId < y.StartId)
			{
				continue;
			}
			if (array == null || allEntry.DocId > Array.FindLast(array, (long id) => id < long.MaxValue))
			{
				num = 0;
				array = y.GetDocIds(allEntry.DocId);
				if (array == null || array.Length == 0 || array[0] == long.MaxValue)
				{
					flag = true;
					continue;
				}
			}
			int num2 = Array.BinarySearch(array, num, array.Length - num - 1, allEntry.DocId);
			if (num2 >= 0)
			{
				num = num2 + 1;
				list.Add(allEntry);
			}
		}
		return list;
	}

	public static IEnumerable<CrawlDBEntry> GetAllEntries(this ICrawlDBStore x)
	{
		long requestDocId = 0L;
		while (true)
		{
			List<CrawlDBEntry> currentChunk = x.GetEntries(requestDocId);
			if (currentChunk == null || currentChunk.Count == 0)
			{
				break;
			}
			foreach (CrawlDBEntry entry in currentChunk)
			{
				if (entry.DocId == long.MaxValue)
				{
					yield break;
				}
				requestDocId = entry.DocId + 1;
				yield return entry;
			}
		}
	}
}
