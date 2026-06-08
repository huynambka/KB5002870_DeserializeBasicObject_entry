using System;
using System.Data;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IBIMonitoringAuthoringSupport
{
	AnnotationSetting GetAnnotationSetting();

	ReportView GetAnalyticReportView(RepositoryLocation analyticReportViewLocation);

	int GetLatestAnalyticReportVersion(Guid analyticReportViewId);

	string GetMdx(RepositoryLocation analyticReportViewLocation);

	Guid SaveTemporaryAnalyticReport(ReportView reportView);

	MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName);

	string[] GetDatabaseNamesFromDataSource(DataSource dataSource);

	DataSet GetPreviewDataSet(int maxrecords, DataSource dataSource);

	NameInfoCollection GetCubeNameInfos(DataSource dataSource);

	Cube GetCubeMetaData(RepositoryLocation DataSourceLocation);

	Cube GetCubeMetaDataForDataSource(DataSource DataSource);

	bool TestConnection(DataSource dataSource);

	DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation);

	DimensionCollection GetDimensionsFromDataSource(DataSource dataSource);

	Cube GetCube(RepositoryLocation dataSourceLocation);

	Cube GetCubeFromDataSource(DataSource dataSource);

	MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName);

	MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName);

	MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType);

	MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName);

	MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName);

	MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count);

	Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship);

	Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship);

	NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation);

	NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource);

	string[] ValidateKpi(RepositoryLocation location);

	string[] ValidateScorecard(RepositoryLocation location);

	URLValidationResult ValidateSiteCollection(out string siteCollectionUrl, out string siteUrl);

	int GetCurrentCultureLcid();

	void GetCurrentUserInfo(out string userUniqueName, out string userDisplayName);

	GridViewData GenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	GridViewData GenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	KpiCollection GetAsKpis(DataSource dataSource, string listUrl);

	DataTable GetParameterDisplayData(ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, GridViewData gridViewData);

	MemberCollection QueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula);

	MemberCollection QueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula);

	CustomFCODefinitionCollection GetRegisteredCustomFCOs(CustomFCOType type);

	FirstClassElementCollection GetListItems(string listUrl);
}
