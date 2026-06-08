using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public static class TaskExtensions
{
	public static void FireAndForget(this Task task)
	{
	}

	public static bool HasCompletedSuccessfully(this Task task)
	{
		if (task.IsCompleted && !task.IsFaulted)
		{
			return !task.IsCanceled;
		}
		return false;
	}
}
