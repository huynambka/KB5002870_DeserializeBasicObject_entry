using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.PerformancePoint.Scorecards.Analytics;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IAdomdDataSourceProvider : IDataSourceProvider
{
	CellSet RunQuery(string query);

	CellSet RunQuery(string query, int sessionTimeout);

	CellSet RunQuery(QueryState query);

	CellSet RunQuery(QueryState query, int sessionTimeout);

	AdomdDataReader RunDataReaderQuery(string query);

	void AccessMetadata(MetadataCallback callback);

	string GetMdx(QueryState query);
}
