using System;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public static class TaskHelper
{
	public static Task CompletedTask = Task.FromResult<object>(null);

	public static IProgress<bool> CancelIfNoProgress(CancellationTokenSource cts, int timeout)
	{
		return new Progress<bool>(delegate
		{
			try
			{
				cts.CancelAfter(timeout);
			}
			catch (ObjectDisposedException)
			{
			}
		});
	}
}
