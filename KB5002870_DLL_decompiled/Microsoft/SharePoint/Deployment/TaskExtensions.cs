using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace Microsoft.SharePoint.Deployment;

internal static class TaskExtensions
{
	public static T GetResultAndUnwrapException<T>(this Task<T> task)
	{
		try
		{
			return task.Result;
		}
		catch (AggregateException ex)
		{
			if (ex.InnerException != null)
			{
				ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			}
			throw;
		}
	}
}
