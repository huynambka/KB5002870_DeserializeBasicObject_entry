using System;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Util;

public class TimeoutHelper : ITimeoutHelper
{
	public static ITimeoutHelper Instance { get; } = new TimeoutHelper();

	public async Task<RunWithTimeoutResult<TResult>> RunWithTimeOut<TResult>(Task<TResult> task, TimeSpan timeout)
	{
		using CancellationTokenSource cts = new CancellationTokenSource();
		Task delayTask = Task.Delay(timeout, cts.Token);
		if (await Task.WhenAny(delayTask, task) == delayTask)
		{
			return new RunWithTimeoutResult<TResult>(timedOut: true, default(TResult));
		}
		cts.Cancel();
		return new RunWithTimeoutResult<TResult>(timedOut: false, await task);
	}
}
