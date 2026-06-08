namespace Microsoft.PerformancePoint.Scorecards;

public interface IDataSourceProvider
{
	bool IsConnectionStringSecure { get; }

	bool SupportsNamedSets { get; }

	bool SupportsTimeIntelligence { get; }

	string EffectiveUserName();

	string LastUpdate();

	void SetDataSource(DataSource dataSource);

	string GetId();

	bool TestConnection();

	QueryResult RunQuery(KpiMeasureCollection kpiMeasures, MemberCollection pageFilters, string tiCurrentDateTime, string tiFormula, TupleCollection memberSlices, IGlobalCache localCache);

	void Validate();
}
