using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

public class TimeIntelligenceQueue<T> : Queue<T>
{
	public T Peek(int x)
	{
		T[] array = ToArray();
		return array[x];
	}
}
