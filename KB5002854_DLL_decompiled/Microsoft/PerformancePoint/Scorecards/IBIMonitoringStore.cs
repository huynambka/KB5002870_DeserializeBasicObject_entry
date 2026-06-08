using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.Analytics;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IBIMonitoringStore
{
	Annotation GetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath);

	Annotation GetAnnotationByID(Guid annotationID);

	AnnotationCollection GetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLocation);

	Annotation CreateAnnotation(Annotation annotation);

	Annotation UpdateAnnotation(Annotation annotation);

	void DeleteAnnotation(Guid annotationID);

	void TrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation);

	void TrimAnnotationByOwner(string owner);

	void TrimAnnotationUntouchedSince(DateTime untouchedSince);

	Dashboard CreateDashboard(string listUrl, Dashboard dashboard);

	Dashboard UpdateDashboard(Dashboard dashboard);

	Dashboard GetDashboard(RepositoryLocation location);

	void DeleteDashboard(RepositoryLocation location);

	void ImportDashboard(string siteUrl, string filename, SerializableDictionary locationMap, SerializableDictionary datasourceMap, string masterPageUrl);

	void ExportDashboard(string filename, string siteCollectionUrl, List<string> itemUrls);

	DataSource CreateDataSource(string listUrl, DataSource dataSource);

	DataSource UpdateDataSource(DataSource dataSource);

	DataSource GetDataSource(RepositoryLocation location);

	void DeleteDataSource(RepositoryLocation location);

	Filter CreateFilter(string listUrl, Filter filter);

	Filter UpdateFilter(Filter filter);

	Filter GetFilter(RepositoryLocation location);

	void DeleteFilter(RepositoryLocation location);

	Indicator CreateIndicator(string listUrl, Indicator newElement);

	Indicator UpdateIndicator(Indicator element);

	Indicator GetIndicator(RepositoryLocation location);

	void DeleteIndicator(RepositoryLocation location);

	Kpi CreateKpi(string listUrl, Kpi kpi);

	Kpi UpdateKpi(Kpi kpi);

	Kpi GetKpi(RepositoryLocation location);

	void DeleteKpi(RepositoryLocation location);

	KpiCollection GetKpisFromScorecard(RepositoryLocation location);

	ReportView CreateReportView(string listUrl, ReportView reportView);

	ReportView UpdateReportView(ReportView reportView);

	ReportView GetReportView(RepositoryLocation location);

	void DeleteReportView(RepositoryLocation location);

	Scorecard CreateScorecard(string listUrl, Scorecard newElement);

	Scorecard UpdateScorecard(Scorecard scorecard);

	Scorecard GetScorecard(RepositoryLocation location);

	void DeleteScorecard(RepositoryLocation location);

	DependentElementInfo GetDependentElements(List<RepositoryLocation> missingItems);
}
