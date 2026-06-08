using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class LinkDBChunkingInfo
{
	internal class MinMaxRowId
	{
		internal long MinRowId { get; private set; }

		internal long MaxRowId { get; private set; }

		internal MinMaxRowId(long min, long max)
		{
			MinRowId = min;
			MaxRowId = max;
		}
	}

	private const char DBSep = ';';

	private const char InternalSep = '_';

	internal static string GetSerializedChunkingInfo(SearchServiceApplication ssa)
	{
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(ssa);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (LinksStore activeLinksStore in searchAnalyticsApi.GetActiveLinksStores())
		{
			long rowIdFirst = 0L;
			long rowIdLast = 0L;
			SearchAnalyticsApi.GetLinksDbRowIdRangeForTaskType(activeLinksStore.Database.SqlSession, LinksStoreMoveTaskExecutor.MoveTaskType.SearchAnalytics, ref rowIdFirst, ref rowIdLast, isShortIdField: false);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}{5}", (num == 0) ? string.Empty : ';'.ToString(), activeLinksStore.Id, '_', rowIdFirst.ToString(CultureInfo.InvariantCulture), '_', rowIdLast.ToString(CultureInfo.InvariantCulture));
			num++;
		}
		return stringBuilder.ToString();
	}

	internal static SortedList<Guid, MinMaxRowId> DeserializeChunkingInfo(string chunkingInfo)
	{
		string[] array = chunkingInfo.Split(';');
		SortedList<Guid, MinMaxRowId> sortedList = new SortedList<Guid, MinMaxRowId>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('_');
			if (array3.Length != 3)
			{
				throw new ArgumentException("Invalid format for LinkDBChunkingInfo");
			}
			if (!Guid.TryParse(array3[0], out var result))
			{
				throw new ArgumentException("Unable to extract Link DB Id from LinkDBChunkingInfo");
			}
			long min;
			long max;
			try
			{
				min = Convert.ToInt64(array3[1], CultureInfo.InvariantCulture);
				max = Convert.ToInt64(array3[2], CultureInfo.InvariantCulture);
			}
			catch (OverflowException)
			{
				throw new ArgumentException("Overflow when trying to convert rowId in LinkDBChunkInfo");
			}
			catch (FormatException)
			{
				throw new ArgumentException("Unable to convert rowId in LinkDBChunkInfo");
			}
			sortedList.Add(result, new MinMaxRowId(min, max));
		}
		return sortedList;
	}
}
