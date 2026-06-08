using System.Collections;

namespace Microsoft.AnalysisServices.Common;

public interface IStructuralComparable
{
	int CompareTo(object other, IComparer comparer);
}
