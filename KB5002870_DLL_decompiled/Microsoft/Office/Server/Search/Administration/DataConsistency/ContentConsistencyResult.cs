using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration.DataConsistency;

public class ContentConsistencyResult<T>
{
	public readonly string SourceA;

	public readonly string SourceB;

	public readonly List<T> ExtrasInSourceA;

	public readonly long TotalCountInA;

	public ContentConsistencyResult(string sourceA, string sourceB, IEnumerable<T> extrasInSourceA, long totalCountInA)
	{
		SourceA = sourceA;
		SourceB = sourceB;
		ExtrasInSourceA = new List<T>(extrasInSourceA);
		TotalCountInA = totalCountInA;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0} extras in {1} vs {2} [Total Count: {3}] [Extra Percentage: {4:P5}] [{5}]]", ExtrasInSourceA.Count, SourceA, SourceB, TotalCountInA, (TotalCountInA != 0) ? ((double)ExtrasInSourceA.Count / (double)TotalCountInA) : 0.0, string.Join(", ", ExtrasInSourceA));
	}
}
