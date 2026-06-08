using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class DataConsistency
{
	private SearchServiceApplication ssa;

	public DataConsistency(SearchServiceApplication ssa)
	{
		this.ssa = ssa;
	}

	internal static List<ContentConsistencyResult<long>> VerifyDocIdConsistency(IContentStore contentStoreA, IContentStore contentStoreB, bool IgnoreExtrasForStoreB = false)
	{
		long num = contentStoreA.StartId;
		long num2 = 0L;
		long num3 = 0L;
		List<long> list = new List<long>();
		List<long> list2 = new List<long>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		ULS.SendTraceTag(5887585u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting DocId consistency check for [ {0} ] ", contentStoreA.Name + " vs " + contentStoreB.Name);
		while (true)
		{
			ULS.SendTraceTag(5854748u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for DocIds from {1} onwards.", contentStoreA.Name, num);
			long[] docIds = contentStoreA.GetDocIds(num);
			List<long> list3 = new List<long>();
			if (docIds != null)
			{
				ULS.SendTraceTag(5854749u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocIds received from {0} : [ {1} ]", contentStoreA.Name, string.Join(",", docIds.Take(100)));
				list3.AddRange(docIds);
				num2 += list3.Count;
			}
			ULS.SendTraceTag(5854750u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of DocIds received from {0} : {1}", list3.Count, contentStoreA.Name);
			if (list3.Count < 1)
			{
				break;
			}
			long num4 = list3.Last();
			ULS.SendTraceTag(5854751u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for DocIds from {1} to {2}", contentStoreB.Name, num, num4);
			long[] docIds2 = contentStoreB.GetDocIds(num, num4);
			List<long> list4 = new List<long>();
			if (docIds2 != null)
			{
				ULS.SendTraceTag(5854752u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocIds received from {0} : [ {1} ]", contentStoreB.Name, string.Join(",", docIds2.Take(100)));
				list4.AddRange(docIds2);
				num3 += list4.Count;
			}
			ULS.SendTraceTag(5854753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of DocIds received from {0} : {1}", list4.Count, contentStoreB.Name);
			list.AddRange(DataConsistencyUtils.Diff(list3, list4));
			if (!IgnoreExtrasForStoreB)
			{
				list2.AddRange(DataConsistencyUtils.Diff(list4, list3));
			}
			if (num4 == long.MaxValue)
			{
				num = num4;
				break;
			}
			num = num4 + 1;
			list3.Clear();
			list4.Clear();
		}
		if (!IgnoreExtrasForStoreB && num != long.MaxValue)
		{
			while (true)
			{
				ULS.SendTraceTag(5854754u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for DocIds from {1} onwards", contentStoreB.Name, num);
				long[] docIds3 = contentStoreB.GetDocIds(num);
				List<long> list5 = new List<long>();
				if (docIds3 != null)
				{
					ULS.SendTraceTag(5854755u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "DocIds received from {0} : [ {1} ]", contentStoreB.Name, string.Join(",", docIds3.Take(100)));
					list5.AddRange(docIds3);
					num3 += list5.Count;
				}
				ULS.SendTraceTag(5854784u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of DocIds received from {0} : {1}", list5.Count, contentStoreB.Name);
				if (list5.Count < 1)
				{
					break;
				}
				list2.AddRange(list5);
				long num5 = list5.Last();
				if (num5 == long.MaxValue)
				{
					break;
				}
				num = num5 + 1;
			}
		}
		List<ContentConsistencyResult<long>> list6 = new List<ContentConsistencyResult<long>>();
		list6.Add(new ContentConsistencyResult<long>(contentStoreA.Name, contentStoreB.Name, list, num2));
		if (!IgnoreExtrasForStoreB)
		{
			list6.Add(new ContentConsistencyResult<long>(contentStoreB.Name, contentStoreA.Name, list2, num3));
		}
		stopwatch.Stop();
		ULS.SendTraceTag(5854785u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Time taken [ {0} ] milliseconds to create diff of [ {1} ] ", stopwatch.ElapsedMilliseconds, contentStoreA.Name + " vs " + contentStoreB.Name);
		return list6;
	}

	internal static List<SignalConsistencyResult> VerifyActorIdConsistency(ISignalStore signalStoreA, ISignalStore signalStoreB)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		IDictionary<Guid, long[]> target = new Dictionary<Guid, long[]>();
		IDictionary<Guid, long[]> target2 = new Dictionary<Guid, long[]>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		ULS.SendTraceTag(6100639u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Starting ActorId consistency check for [ {0} ] ", signalStoreA.Name + " vs " + signalStoreB.Name);
		while (true)
		{
			ULS.SendTraceTag(6100640u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for ActorIds from {1} onwards", signalStoreA.Name, num);
			ActorIdentifiers actorIds = signalStoreA.GetActorIds(num);
			long num4 = DataConsistencyUtils.TotalIdCount(actorIds.Ids);
			ULS.SendTraceTag(6100641u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of ActorIds received from {0} : {1}", signalStoreA.Name, num4);
			if (actorIds.Ids == null || num4 < 1)
			{
				break;
			}
			long lastId = actorIds.LastId;
			ULS.SendTraceTag(6100642u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for ActorIds from {1} to {2}", signalStoreB.Name, num, lastId);
			ActorIdentifiers actorIds2 = signalStoreB.GetActorIds(num, lastId);
			long num5 = DataConsistencyUtils.TotalIdCount(actorIds2.Ids);
			ULS.SendTraceTag(6100643u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of ActorIds received from {0} : {1}", signalStoreB.Name, num5);
			if (actorIds.Ids != null)
			{
				DataConsistencyUtils.DictonaryAddRange(DataConsistencyUtils.Diff(actorIds.Ids, actorIds2.Ids), ref target);
				num2 += num4;
			}
			if (actorIds2.Ids != null)
			{
				DataConsistencyUtils.DictonaryAddRange(DataConsistencyUtils.Diff(actorIds2.Ids, actorIds.Ids), ref target2);
				num3 += num5;
			}
			if (lastId == long.MaxValue)
			{
				num = lastId;
				break;
			}
			num = lastId + 1;
		}
		if (num != long.MaxValue)
		{
			while (true)
			{
				ULS.SendTraceTag(6100672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Requesting {0} for ActorIds from {1} onwards", signalStoreB.Name, num);
				ActorIdentifiers actorIds3 = signalStoreB.GetActorIds(num);
				long num6 = DataConsistencyUtils.TotalIdCount(actorIds3.Ids);
				ULS.SendTraceTag(6100673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Number of ActorIds received from {0} : {1}", signalStoreB.Name, num6);
				if (actorIds3.Ids == null || num6 < 1)
				{
					break;
				}
				DataConsistencyUtils.DictonaryAddRange(actorIds3.Ids, ref target2);
				num3 += num6;
				long lastId2 = actorIds3.LastId;
				if (lastId2 == long.MaxValue)
				{
					break;
				}
				num = lastId2 + 1;
			}
		}
		List<SignalConsistencyResult> list = new List<SignalConsistencyResult>();
		list.Add(new SignalConsistencyResult(signalStoreA.Name, signalStoreB.Name, target, num2));
		list.Add(new SignalConsistencyResult(signalStoreB.Name, signalStoreA.Name, target2, num3));
		List<SignalConsistencyResult> result = list;
		stopwatch.Stop();
		ULS.SendTraceTag(5854786u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Time taken [ {0} ] milliseconds to create diff of [ {1} ] ", stopwatch.ElapsedMilliseconds, signalStoreA.Name + " vs " + signalStoreB.Name);
		return result;
	}

	public List<SignalConsistencyResult> VerifySignalConsistency()
	{
		SystemClient val = null;
		List<SignalConsistencyResult> list = new List<SignalConsistencyResult>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			val = ssa.GetSystemClient();
			GraphIndexStore signalStoreA = new GraphIndexStore(val);
			AnalyticsStore signalStoreB = new AnalyticsStore(ssa);
			list.AddRange(VerifyActorIdConsistency(signalStoreA, signalStoreB));
		}
		finally
		{
			if (val != null)
			{
				((AbstractSystemClient)val).Disconnect();
			}
		}
		stopwatch.Stop();
		ULS.SendTraceTag(5854787u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "VerifySignalConsistency [ Created Date : {0} ] [ Time Taken : {1} milliseconds] Detailed Report : [ {2} ]", DateTime.Now, stopwatch.ElapsedMilliseconds, string.Join(" - ", list.Take(100)));
		return list;
	}

	private ContentConsistencyResult<CrawlDBEntry> IntersectCrawlDBEntriesWithFastIndex(FastIndexStore.FastIndexStoreFilter indexFilter, CrawlDBContentFilter crawlDBFilter)
	{
		ContentConsistencyResult<CrawlDBEntry> contentConsistencyResult = null;
		SystemClient systemClient = ssa.GetSystemClient();
		try
		{
			FastIndexStore fastIndexStore = new FastIndexStore(systemClient, indexFilter);
			CrawlDBStore crawlDBStore = new CrawlDBStore(ssa, crawlDBFilter);
			long count = 0L;
			List<CrawlDBEntry> extrasInSourceA = new List<CrawlDBEntry>(crawlDBStore.IntersectWith(fastIndexStore, out count));
			return new ContentConsistencyResult<CrawlDBEntry>(fastIndexStore.Name, crawlDBStore.Name, extrasInSourceA, count);
		}
		finally
		{
			((IDisposable)systemClient)?.Dispose();
		}
	}

	public ContentConsistencyResult<CrawlDBEntry> VerifyNoIndexDocIdConsistency()
	{
		return IntersectCrawlDBEntriesWithFastIndex(FastIndexStore.FastIndexStoreFilter.Indexed, CrawlDBContentFilter.NoIndex);
	}

	public ContentConsistencyResult<CrawlDBEntry> VerifyDeletedDocIdConsistency()
	{
		return IntersectCrawlDBEntriesWithFastIndex(FastIndexStore.FastIndexStoreFilter.Indexed, CrawlDBContentFilter.DeletedNotReused);
	}

	public List<ContentConsistencyResult<long>> VerifyContentConsistency()
	{
		SystemClient val = null;
		List<ContentConsistencyResult<long>> list = new List<ContentConsistencyResult<long>>();
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			val = ssa.GetSystemClient();
			FastIndexStore contentStoreA = new FastIndexStore(val, FastIndexStore.FastIndexStoreFilter.Indexed);
			CrawlDBStore contentStoreB = new CrawlDBStore(ssa, CrawlDBContentFilter.Indexed);
			list.AddRange(VerifyDocIdConsistency(contentStoreA, contentStoreB));
		}
		finally
		{
			if (val != null)
			{
				((AbstractSystemClient)val).Disconnect();
			}
		}
		stopwatch.Stop();
		ULS.SendTraceTag(5854788u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "VerifyContentConsistency [ Created Date : {0} ] [ Time Taken : {1} milliseconds] Detailed Report : [ {2} ]", DateTime.Now, stopwatch.ElapsedMilliseconds, string.Join(" - ", list.Take(100)));
		return list;
	}
}
