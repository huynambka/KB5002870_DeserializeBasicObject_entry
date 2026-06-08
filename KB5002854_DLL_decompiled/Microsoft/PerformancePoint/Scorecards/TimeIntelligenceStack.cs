using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

public class TimeIntelligenceStack<T> : Stack<T>
{
	public T Peek(int x)
	{
		T[] array = ToArray();
		return array[x];
	}
}
