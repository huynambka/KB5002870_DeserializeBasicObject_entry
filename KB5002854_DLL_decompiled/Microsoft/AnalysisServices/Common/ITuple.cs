using System.Collections;
using System.Text;

namespace Microsoft.AnalysisServices.Common;

public interface ITuple
{
	int Size { get; }

	string ToString(StringBuilder sb);

	int GetHashCode(IEqualityComparer comparer);
}
