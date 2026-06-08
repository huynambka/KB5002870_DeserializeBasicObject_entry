using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IBIMonitoringServiceApplicationProxy
{
	Annotation CreateAnnotation(Annotation annotation);

	DataSource CreateDataSource(string listUrl, DataSource dataSource);

	string CreateNavigationMetadata(string targetControlId, string targetControlType, string olapContextId, string metadataContextId, string reportId, string metadataAction);

	void CreateReportHtml(out string html, out string script, bool accessibilityMode, AjaxOlapRenderRequestRecord renderRequest);

	void DeleteAnnotation(Guid annotationID);

	void DeleteDataSource(RepositoryLocation location);

	OfficeExportInfo ExportReport(ExportSettings exportSettings, RepositoryLocation reportLocation, WebPartContext webPartContext);

	OfficeExportInfo ExportScorecard(ExportSettings exportSettings, RepositoryLocation scorecardLocation, WebPartContext webPartContext);

	GridViewData GenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	GridViewData GenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	AnnotationCollection GetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLoc);

	ReportView GetAnalyticReportView(RepositoryLocation analyticReportViewLocation);

	ReportView GetStrategyMapReportView(RepositoryLocation strategyMapReportViewLocation);

	Annotation GetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath);

	Annotation GetAnnotationByID(Guid annotationID);

	AnnotationSetting GetAnnotationSetting();

	KpiCollection GetAsKpis(DataSource dataSource, string listUrl);

	Cube GetCube(RepositoryLocation dataSourceLocation);

	Cube GetCubeFromDataSource(DataSource dataSource);

	Cube GetCubeMetaData(RepositoryLocation dataSourceLocation);

	Cube GetCubeMetaDataForDataSource(DataSource dataSource);

	NameInfoCollection GetCubeNameInfos(DataSource dataSource);

	string[] GetDatabaseNamesFromDataSource(DataSource dataSource);

	DataSource GetDataSource(RepositoryLocation location);

	DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation);

	DimensionCollection GetDimensionsFromDataSource(DataSource dataSource);

	string GetDrillThroughPreview(RepositoryLocation fcoLocation, string isScorecard, string page, string tupleXml, string resultTableIndex, string isAccessibleMode, out string title, out byte[] officeDocumentBytes, out string documentFileName);

	ResourceDependencies GetFilterDependencies(RepositoryLocation filterLocation);

	DataTable GetFilterDisplayData(RepositoryLocation filterLocation, ParameterDefinition parameterDefinition, List<string> selections, bool useSavedUserSelections, bool selectionsOnly, WebPartContext webPartContext);

	KpiCollection GetKpisFromScorecard(RepositoryLocation scorecardLocation);

	int GetLatestAnalyticReportVersion(Guid analyticReportViewId);

	FirstClassElementCollection GetListItems(string listUrl);

	DependentElementInfo GetDependentElements(List<RepositoryLocation> missingItems);

	string GetMdx(RepositoryLocation analyticReportViewLocation);

	DataTable GetParameterDisplayData(RepositoryLocation providerLocation, ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, WebPartContext webPartContext);

	DataTable GetParameterMessageData(RepositoryLocation providerLocation, ParameterMessage parameterMessage, RepositoryLocation parameterSourceLocation, ParameterMapping parameterMapping, WebPartContext webPartContext);

	DataSet GetPreviewDataSet(int maxRecords, DataSource dataSource);

	MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName);

	CustomFCODefinitionCollection GetRegisteredCustomFCOs(CustomFCOType type);

	string GetRenderControlPreview(RepositoryLocation fcoLocation, string viewType, string width, string height, string nav, string isDesigner, string pageQuery);

	ResourceDependencies GetReportDependencies(RepositoryLocation reportLocation);

	bool GetReportViewImageData(string tempFcoLocation, string key, int height, int width, int colStart, int colCount, out string mimeType, out string viewHtml, out byte[] bytesImageData);

	ResourceDependencies GetScorecardDependencies(RepositoryLocation scorecardLocation);

	Setting GetSetting(string key);

	SettingCollection GetSettings();

	string GetSettingValue(string key);

	MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType);

	MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName);

	MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count);

	MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName);

	MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName);

	MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName);

	NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation);

	NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource);

	Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship);

	Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship);

	MemberCollection QueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula);

	MemberCollection QueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula);

	void RenderFilter(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation filterLocation, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext);

	void RenderReport(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation reportLocation, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext, bool isAccessibilityMode);

	void RenderScorecard(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLoc, string renderTargetId, Unit availableHeight, Unit availableWidth, WebPartContext webPartContext, bool isAccessibilityMode);

	void RenderScorecardAjaxControl(out string html, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLocation, string renderTargetId, string scorecardControlId, string scorecardControlType, WebPartContext webPartContext);

	bool ReportSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation reportLocation);

	void SaveFilterValues(RepositoryLocation elementLocation, ParameterDefinition parameterDefinition, List<string> selections);

	Guid SaveTemporaryAnalyticReport(ReportView reportView);

	Guid SaveTemporaryStrategyMapReport(ReportView reportView);

	bool ScorecardSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation scorecardLocation);

	bool TestConnection(DataSource dataSource);

	void TrimAnnotationByOwner(string Owner);

	void TrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation);

	void TrimAnnotationUntouchedSince(DateTime untouchedSince);

	Annotation UpdateAnnotation(Annotation annotation);

	DataSource UpdateDataSource(DataSource dataSource);

	void UpdateSettingValue(string key, string value);

	string[] ValidateKpi(RepositoryLocation location);

	string[] ValidateScorecard(RepositoryLocation location);

	URLValidationResult ValidateSiteCollection(out string siteCollectionUrl, out string siteUrl);

	ParameterSearchResultRecord SearchParameterDisplayData(ParameterSearchRequest parameterSearchRequest, WebPartContext webPartContext);

	ParameterSearchResultRecord GetRemainingSearchResults(ParameterSearchRequest parameterSearchRequest, WebPartContext webPartContext);

	ParameterGetRemainingResultRecord GetRemainingParameterDisplayData(RepositoryLocation parameterLocation, WebPartContext webPartContext);
}
