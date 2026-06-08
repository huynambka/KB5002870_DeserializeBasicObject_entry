using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class SolutionCacheTracking
{
	private const int _lockTimeOut = 10;

	private const int _maxRemovedAllowed = 5;

	private const int _scanWindow = 120;

	private static ReaderWriterLock _dictionaryLock = new ReaderWriterLock();

	private static Dictionary<string, int> _solutions = new Dictionary<string, int>(StringComparer.Ordinal);

	private static DateTime _lastCleared = DateTime.Now;

	private static void IncrementSolutionCount(string solutionId)
	{
		try
		{
			_dictionaryLock.AcquireWriterLock(10);
			try
			{
				if (DateTime.Now.Subtract(_lastCleared).TotalSeconds >= 120.0)
				{
					_solutions.Clear();
					_lastCleared = DateTime.Now;
				}
				if (_solutions.ContainsKey(solutionId))
				{
					if (_solutions[solutionId]++ > 5)
					{
						Monitoring.LogEventTag(1831958369u, MonitoringEvent.IpfsSolutionCacheChurning);
						_solutions.Clear();
					}
				}
				else
				{
					_solutions.Add(solutionId, 0);
				}
			}
			finally
			{
				_dictionaryLock.ReleaseWriterLock();
			}
		}
		catch (ApplicationException)
		{
			ULS.SendTraceTag(1831958370u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "The writer lock request timed out.");
		}
	}

	internal static void SolutionRemovedFromCache(string solutionId)
	{
		IncrementSolutionCount(solutionId);
	}
}
