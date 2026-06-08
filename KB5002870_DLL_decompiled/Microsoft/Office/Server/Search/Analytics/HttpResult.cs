using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Office.Server.Search.Analytics;

internal class HttpResult
{
	internal static readonly string EntityPostThrottled = "EntityPostThrottled";

	private static readonly List<string> RetriableErrorCodes = new List<string> { "ErrorInternalServerTransientError", "ErrorADUnavailable", "TaskCanceled" };

	internal bool Succeeded { get; set; }

	internal ErrorInfo Error { get; set; }

	internal TimeSpan? RetryAfter { get; set; }

	internal int RetryAttempt { get; set; }

	internal bool AppTokenReadFromCache { get; set; }

	internal bool IsRetriable()
	{
		if (Error != null)
		{
			if ((Error.HttpCode != (HttpStatusCode)429 || !(Error.ErrorCode != EntityPostThrottled)) && Error.HttpCode != HttpStatusCode.ServiceUnavailable && Error.HttpCode != HttpStatusCode.Unauthorized)
			{
				return RetriableErrorCodes.Contains(Error.ErrorCode);
			}
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format("Success:{0} HttpCode:'{1}' ErrorCode:'{2}', RetryAfter (seconds):'{3}' RetryAttempt:{4}", Succeeded, (Error == null) ? string.Empty : Error.HttpCode.ToString(), (Error == null) ? string.Empty : Error.ErrorCode, RetryAfter.HasValue ? RetryAfter.Value.Seconds.ToString() : "n/a", RetryAttempt);
	}
}
