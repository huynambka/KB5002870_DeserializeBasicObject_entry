using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Builder;

internal class NotFound
{
	private static readonly Task Completed = CreateCompletedTask();

	private static Task CreateCompletedTask()
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		taskCompletionSource.SetResult(null);
		return taskCompletionSource.Task;
	}

	public Task Invoke(IDictionary<string, object> env)
	{
		env["owin.ResponseStatusCode"] = 404;
		return Completed;
	}
}
