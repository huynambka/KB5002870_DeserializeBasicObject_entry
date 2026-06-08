using System;
using System.Threading;

namespace Microsoft.Office.Web.Common;

internal class CheckFailureValue
{
	private int _failureCount;

	public int FailureCount => _failureCount;

	public DateTime FirstHitTimeStamp { get; set; }

	public CheckFailureValue()
	{
		_failureCount = 0;
	}

	public void IncrementFailureCount()
	{
		Interlocked.Increment(ref _failureCount);
	}
}
