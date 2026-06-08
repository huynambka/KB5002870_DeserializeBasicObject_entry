using System.Collections;

namespace Microsoft.AnalysisServices.Common;

public interface IStructuralEquatable
{
	bool Equals(object other, IEqualityComparer comparer);

	int GetHashCode(IEqualityComparer comparer);
}
