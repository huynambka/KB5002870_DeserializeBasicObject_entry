namespace Microsoft.Office.Web.Common.Util;

public struct RunWithTimeoutResult<TResult>
{
	public TResult Result { get; }

	public bool TimedOut { get; }

	public RunWithTimeoutResult(bool timedOut, TResult result)
	{
		TimedOut = timedOut;
		Result = result;
	}
}
