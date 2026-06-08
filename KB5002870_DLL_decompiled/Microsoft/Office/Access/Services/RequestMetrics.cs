using System.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal class RequestMetrics
{
	private long m_sqlRequestsCount;

	private long m_totalTimeSpentInSqlRequests;

	private Stopwatch m_requestStopWatch;

	internal long SqlRequestsCount => m_sqlRequestsCount;

	internal long TotalTimeSpentInSqlRequests => m_totalTimeSpentInSqlRequests;

	internal long TotalTimeSpentInRequest => m_requestStopWatch.ElapsedMilliseconds;

	public RequestMetrics()
	{
		m_sqlRequestsCount = 0L;
		m_totalTimeSpentInSqlRequests = 0L;
		m_requestStopWatch = new Stopwatch();
		m_requestStopWatch.Start();
	}

	internal void AddSqlRequestDuration(long duration)
	{
		m_sqlRequestsCount++;
		m_totalTimeSpentInSqlRequests += duration;
	}
}
