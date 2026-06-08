using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

public interface ISortableCollection : IList, ICollection, IEnumerable
{
	void Sort(IComparer comparer);
}
