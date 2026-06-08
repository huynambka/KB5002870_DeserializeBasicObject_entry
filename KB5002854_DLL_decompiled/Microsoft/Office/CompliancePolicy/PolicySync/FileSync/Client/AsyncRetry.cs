using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal class AsyncRetry
{
	public static async Task<IEnumerable<TResult>> RunWithRetriesAsync<TInput, TResult>(TInput input, Func<TInput, CancellationToken, ExecutionLogger, TResult, Task<TResult>> asyncFunc, Func<TResult, bool> shouldRetry, IEnumerable<TimeSpan> retryIntervals, CancellationToken cancellationToken, ExecutionLogger logger, int numberOfTimesToTry = 3) where TResult : class
	{
		List<TimeSpan> retryIntervalsList = ValidateAndSetDefaultRetryIntervals(retryIntervals, numberOfTimesToTry);
		logger.LogData(LogLevel.Information, string.Format("Going to try {0} number of times at these intervals: {1}.", numberOfTimesToTry, string.Join<string>(",", retryIntervalsList.Select((TimeSpan interval) => interval.ToString("d'd 'h'h 'm'm 's's'")))));
		List<TResult> responses = new List<TResult>();
		for (int retry = 0; retry < numberOfTimesToTry; retry++)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				break;
			}
			logger.EndStageAndTransitionToStage(string.Empty, ProcessingStage.AsyncRetryAttempt, $"#{retry + 1}.");
			try
			{
				if (retry > 0)
				{
					logger.LogData(LogLevel.Information, string.Format("Delaying the next retry by: {0}.", retryIntervalsList[retry - 1].ToString("d'd 'h'h 'm'm 's's'")));
					await Task.Delay(retryIntervalsList[retry - 1], cancellationToken);
				}
				logger.LogData(LogLevel.Information, "Starting the attempt");
				TResult t = await asyncFunc(input, cancellationToken, logger, (responses.Count > 0) ? responses[responses.Count - 1] : null);
				logger.LogData(LogLevel.Information, $"Attempt Response Received: {t.ToLogStringGeneric()}.");
				responses.Add(t);
				if (!shouldRetry(t))
				{
					logger.LogData(LogLevel.Information, "Non-retriable response. Breaking Retry loop.");
					break;
				}
			}
			catch (OperationCanceledException exception)
			{
				logger.LogData(LogLevel.Error, $"Operation was cancelled. Swallow and return. Ex:{exception.ToLogString()}.");
			}
		}
		return responses;
	}

	internal static List<TimeSpan> ValidateAndSetDefaultRetryIntervals(IEnumerable<TimeSpan> retryIntervals, int numberOfTimesToTry = 3)
	{
		if (numberOfTimesToTry <= 0)
		{
			throw new AsyncRetryException($"Invalid number of times to try: {numberOfTimesToTry}. Must be greater than 0.");
		}
		List<TimeSpan> list;
		if (retryIntervals != null)
		{
			list = retryIntervals.ToList();
		}
		else
		{
			List<TimeSpan> list2 = new List<TimeSpan>();
			list2.Add(new TimeSpan(0, 0, 2));
			list2.Add(new TimeSpan(0, 0, 10));
			list = list2;
		}
		List<TimeSpan> list3 = list;
		while (list3.Count < numberOfTimesToTry - 1)
		{
			list3.Add(list3[list3.Count - 1]);
		}
		return list3;
	}
}
