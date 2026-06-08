using System;
using System.Linq;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

public static class QueryExecutorUtils
{
	public static bool IsPermanentFailure(this IQueryTask task)
	{
		return IsPermanentFailure(task.FailCause);
	}

	public static bool IsPermanentFailure(Exception failCause)
	{
		if (failCause is AggregateException ex)
		{
			failCause = ex.InnerExceptions.FirstOrDefault((Exception x) => !(x is PermanentFailureException));
			return failCause == null;
		}
		return failCause is PermanentFailureException;
	}
}
