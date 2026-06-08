using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet;

public interface IResultSet
{
	Collection<ResultAxis> Axes { get; }

	ResultCellCollection Cells { get; }
}
