using System;
using System.Diagnostics;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal sealed class EventTimer
{
	public enum Type
	{
		Query,
		DocSum
	}

	private readonly Type type;

	private readonly int ulsHandle;

	private string nodeName;

	private readonly Guid correlationId;

	private readonly Guid applicationId;

	private long totalTicks;

	private long createAggrSpecTicks;

	private long loadRefinerResultsTicks;

	private long firstPassTicks;

	private long firstPassMergeTicks;

	private long secondPassTicks;

	private int queryTaskCount;

	private long taskQueueMilliseconds;

	private long taskTransferMilliseconds;

	private long queryLookupMilliseconds;

	private long docSumLookupMilliseconds;

	private long totalHits;

	private long totalHitsIncludingDuplicates;

	private long totalNumberOfBytesReceived;

	public EventTimer()
	{
	}

	public EventTimer(Guid applicationId, string nodeName, Guid correlationId, Type type, int ulsHandle)
	{
		this.applicationId = applicationId;
		this.nodeName = nodeName;
		this.correlationId = correlationId;
		this.type = type;
		this.ulsHandle = ulsHandle;
		if (type == Type.Query)
		{
			ULS.PerfmonInstanceEvent(ulsHandle, (PCIDBase)(object)PCID.NumQueryLookupOps);
		}
		else
		{
			ULS.PerfmonInstanceEvent(ulsHandle, (PCIDBase)(object)PCID.NumDocSumLookupOps);
		}
	}

	public void Start()
	{
		totalTicks = Stopwatch.GetTimestamp();
	}

	public void Stop()
	{
		totalTicks = Stopwatch.GetTimestamp() - totalTicks;
		ULSEvent.eventSearch_SPQueryLookup.Send(applicationId, nodeName, correlationId, (type == Type.Query) ? "Query" : "DocSum", GetMs(totalTicks), taskQueueMilliseconds, taskTransferMilliseconds, GetMs(createAggrSpecTicks + loadRefinerResultsTicks), GetMs(firstPassMergeTicks), totalHits, totalHitsIncludingDuplicates, totalNumberOfBytesReceived, queryLookupMilliseconds, docSumLookupMilliseconds, GetMs(firstPassTicks), GetMs(secondPassTicks));
		if (type == Type.Query)
		{
			ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.QueryLookupTime, GetMs(totalTicks));
			ULS.PerfmonInstanceIncrement(ulsHandle, (PCIDBase)(object)PCID.AvgQueryLookupTime, GetMs(totalTicks));
			ULS.PerfmonInstanceEvent(ulsHandle, (PCIDBase)(object)PCID.AvgQueryLookupTimeBase);
		}
		else
		{
			ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.DocSumLookupTime, GetMs(totalTicks));
			ULS.PerfmonInstanceIncrement(ulsHandle, (PCIDBase)(object)PCID.AvgDocSumLookupTime, GetMs(totalTicks));
			ULS.PerfmonInstanceEvent(ulsHandle, (PCIDBase)(object)PCID.AvgDocSumLookupTimeBase);
		}
	}

	public void StartCreateAggrSpec()
	{
		createAggrSpecTicks = Stopwatch.GetTimestamp();
	}

	public void StopCreateAggrSpec()
	{
		createAggrSpecTicks = Stopwatch.GetTimestamp() - createAggrSpecTicks;
	}

	public void StartFirstPass()
	{
		firstPassTicks = Stopwatch.GetTimestamp();
	}

	public void StopFirstPass()
	{
		firstPassTicks = Stopwatch.GetTimestamp() - firstPassTicks;
	}

	public void StartFirstPassMerge()
	{
		firstPassMergeTicks = Stopwatch.GetTimestamp();
	}

	public void StopFirstPassMerge()
	{
		firstPassMergeTicks = Stopwatch.GetTimestamp() - firstPassMergeTicks;
	}

	public void StartLoadRefinerResult()
	{
		loadRefinerResultsTicks = Stopwatch.GetTimestamp();
	}

	public void StopLoadRefinerResult()
	{
		loadRefinerResultsTicks = Stopwatch.GetTimestamp() - loadRefinerResultsTicks;
	}

	public void StartSecondPass()
	{
		secondPassTicks = Stopwatch.GetTimestamp();
	}

	public void StopSecondPass()
	{
		secondPassTicks = Stopwatch.GetTimestamp() - secondPassTicks;
	}

	public void AddEventData(int sessionQueryTaskCount, long averageQueryTaskQueuingMilliseconds, long maxQueryTaskTransferMilliseconds, long queryLookupTime, long docSumLookupTime, long totalHits, long totalHitsIncludingDuplicates, long totalNumberOfBytesReceived)
	{
		long num = taskQueueMilliseconds * queryTaskCount + averageQueryTaskQueuingMilliseconds * sessionQueryTaskCount;
		queryTaskCount += sessionQueryTaskCount;
		taskQueueMilliseconds = num / Math.Max(1, queryTaskCount);
		taskTransferMilliseconds += maxQueryTaskTransferMilliseconds;
		taskQueueMilliseconds = averageQueryTaskQueuingMilliseconds;
		queryLookupMilliseconds += queryLookupTime;
		docSumLookupMilliseconds += docSumLookupTime;
		this.totalHits += totalHits;
		this.totalHitsIncludingDuplicates += totalHitsIncludingDuplicates;
		this.totalNumberOfBytesReceived += totalNumberOfBytesReceived;
	}

	private static long GetMs(long ticks)
	{
		return ticks * 1000 / Stopwatch.Frequency;
	}
}
