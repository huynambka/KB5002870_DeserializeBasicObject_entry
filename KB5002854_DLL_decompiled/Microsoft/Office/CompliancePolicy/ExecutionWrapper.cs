using System;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy;

internal static class ExecutionWrapper
{
	public static void DoRetriableWork(Action doWork, uint retryTimes, Func<Exception, bool> isRetriableError, bool mapGrayException = true)
	{
		uint num = 0u;
		while (true)
		{
			try
			{
				if (mapGrayException)
				{
					GrayException.MapAndReportGrayExceptions(doWork);
				}
				else
				{
					doWork();
				}
				break;
			}
			catch (Exception arg)
			{
				if (isRetriableError(arg) && num < retryTimes)
				{
					num++;
					Thread.Sleep(1000);
					continue;
				}
				throw;
			}
		}
	}

	public static void DoRetriableWorkAndLogIfFail(Action doWork, uint retryTimes, Func<Exception, bool> isRetriableError, ExecutionLog logger, string logClient, string tenantId, string correlationId, ExecutionLog.EventType eventType, string tag, string contextData, bool mapGrayException = true)
	{
		try
		{
			DoRetriableWork(doWork, retryTimes, isRetriableError, mapGrayException);
		}
		catch (Exception exception)
		{
			logger.LogOneEntry(logClient, tenantId, correlationId, eventType, tag, contextData, exception);
			throw;
		}
	}
}
