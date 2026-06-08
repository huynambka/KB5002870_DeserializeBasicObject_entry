using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class TooManyRequestsException : UnexpectedErrorException
{
	public DateTime? TimeToRetryAfter { get; private set; }

	public TooManyRequestsException(DateTime? timeToRetryAfter, string s)
		: base(s)
	{
		TimeToRetryAfter = timeToRetryAfter;
	}
}
