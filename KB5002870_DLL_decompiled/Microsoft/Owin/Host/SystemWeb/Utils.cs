using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Host.SystemWeb;

internal static class Utils
{
	internal static Task CompletedTask = CreateCompletedTask();

	internal static Task CancelledTask = CreateCancelledTask();

	private static Task CreateCompletedTask()
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		taskCompletionSource.TrySetResult(null);
		return taskCompletionSource.Task;
	}

	private static Task CreateCancelledTask()
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		taskCompletionSource.TrySetCanceled();
		return taskCompletionSource.Task;
	}

	internal static Task CreateFaultedTask(Exception ex)
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		taskCompletionSource.TrySetException(ex);
		return taskCompletionSource.Task;
	}

	internal static string NormalizePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path ?? string.Empty;
		}
		if (path.Length == 1)
		{
			if (path[0] != '/')
			{
				return '/' + path;
			}
			return string.Empty;
		}
		if (path[0] != '/')
		{
			return '/' + path;
		}
		return path;
	}
}
