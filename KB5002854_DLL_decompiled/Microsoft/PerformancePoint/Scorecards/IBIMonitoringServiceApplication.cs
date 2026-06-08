using System;
using System.Collections.Generic;
using System.Data;
using System.ServiceModel;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
[ServiceContract(Namespace = "http://www.microsoft.com/performancepoint/scorecards")]
[XmlSerializerFormat]
public interface IBIMonitoringServiceApplication
{
	TrustedLocationCollection GetTrustedLocations();

	string GetDatabaseConnectionString();

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string GetMdx(RepositoryLocation analyticReportViewLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Guid SaveTemporaryAnalyticReport(ReportView reportView);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Guid SaveTemporaryStrategyMapReport(ReportView reportView);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string[] GetDatabaseNamesFromDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataSet GetPreviewDataSet(int maxrecords, DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	NameInfoCollection GetCubeNameInfos(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Cube GetCubeMetaData(RepositoryLocation dataSourceLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Cube GetCubeMetaDataForDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	bool TestConnection(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DimensionCollection GetDimensionsFromDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Cube GetCube(RepositoryLocation dataSourceLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Cube GetCubeFromDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string[] ValidateKpi(RepositoryLocation location);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string[] ValidateScorecard(RepositoryLocation location);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	URLValidationResult ValidateSiteCollection();

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void MaintenanceJob();

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	GridViewData GenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	GridViewData GenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	KpiCollection GetAsKpis(DataSource dataSource, string listUrl);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataTable GetParameterDisplayData(RepositoryLocation providerLocation, ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataTable GetFilterDisplayData(RepositoryLocation filterLocation, ParameterDefinition parameterDefinition, List<string> selections, bool useSavedUserSelections, bool selectionsOnly, WebPartContext webPartContext);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataTable GetParameterMessageData(RepositoryLocation providerLocation, ParameterMessage parameterMessage, RepositoryLocation parameterSourceLocation, ParameterMapping parameterMapping, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	MemberCollection QueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	CustomFCODefinitionCollection GetRegisteredCustomFCOs(CustomFCOType type);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void CreateReportHtml(bool proxyCacheAttempt, out string proxyCacheKey, out SubstitutionList proxyCacheSubs, out DateTime proxyCacheExpiration, out string html, out string script, string targetControlId, string targetControlType, string olapContextId, int availableHeight, int availableWidth, RepositoryLocation reportLocation, string inboundParameters, string navigationAction, string viewProps, bool isAccessibilityMode);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string CreateNavigationMetadata(string targetControlId, string targetControlType, string olapContextId, string metadataContextId, RepositoryLocation reportLocation, string metadataAction);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ResourceDependencies GetFilterDependencies(RepositoryLocation filterLocation);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void RenderFilter(out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation filterLocation, string renderTargetId, string availableHeight, string availableWidth, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ResourceDependencies GetReportDependencies(RepositoryLocation reportLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	bool ReportSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation reportLocation);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	OfficeExportInfo ExportReport(string exportSettings, RepositoryLocation reportLocation, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	bool ScorecardSupportsExportFormat(ExportFormat itemFormat, RepositoryLocation scorecardLocation);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	OfficeExportInfo ExportScorecard(string exportSettings, RepositoryLocation scorecardLocation, WebPartContext webPartContext);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void RenderReport(bool proxyCacheAttempt, out string proxyCacheKey, out SubstitutionList proxyCacheSubs, out DateTime proxyCacheExpiration, out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation reportLocation, string renderTargetId, string availableHeight, string availableWidth, WebPartContext webPartContext, bool isAccessibilityMode);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ResourceDependencies GetScorecardDependencies(RepositoryLocation scorecardLocation);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void RenderScorecard(bool proxyCacheAttempt, out string proxyCacheKey, out SubstitutionList proxyCacheSubs, out DateTime proxyCacheExpiration, out string html, out string script, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLocation, string renderTargetId, string availableHeight, string availableWidth, WebPartContext webPartContext, bool isAccessibilityMode);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void RenderScorecardAjaxControl(out string html, out WebPartContextUpdate webPartContextUpdate, RepositoryLocation scorecardLocation, string renderTargetId, string scorecardControlId, string scorecardControlType, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string GetRenderControlPreview(RepositoryLocation fcoLocation, string viewType, string width, string height, string nav, string isDesigner, string pageQuery);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string GetDrillThroughPreview(RepositoryLocation fcoLocation, string isScorecard, string page, string tupleXml, string resultTableIndex, string isAccessibleMode, out string title, out byte[] officeDocumentBytes, out string documentFileName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DecompRenderResultRecord DecompStartAnalyze(string type, string location, DecompTupleRecord tupleRecord, DecompQueryParameters queryParameters, string viewState);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DecompRenderResultRecord DecompAutoExpand(string navigationContext, DecompQueryParameters queryParameters, string levelUniqueName, string itemUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DecompNavigationList DecompCreateNavigationList(string navigationContext, string levelUniqueName, string itemUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DecompMemberProperties DecompGetMemberProperties(string navigationContext, string itemUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DecompRenderResultRecord DecompExpand(string navigationContext, DecompQueryParameters queryParameters, string levelUniqueName, string itemUniqueName, string navigationItemUniqueName);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	bool GetReportViewImageData(bool proxyCacheAttempt, string externalkey, out string key, out DateTime proxyCacheExpiration, RepositoryLocation tempFcoLocation, int height, int width, int colStart, int colCount, out string mimeType, out string viewHtml, out byte[] bytesImageData);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Annotation GetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Annotation GetAnnotationByID(Guid annotationID);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	AnnotationCollection GetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Annotation CreateAnnotation(Annotation annotation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Annotation UpdateAnnotation(Annotation annotation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void DeleteAnnotation(Guid annotationID);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void TrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void TrimAnnotationByOwner(string owner);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void TrimAnnotationUntouchedSince(DateTime untouchedSince);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataSource CreateDataSource(string listUrl, DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataSource UpdateDataSource(DataSource dataSource);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DataSource GetDataSource(RepositoryLocation location);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void DeleteDataSource(RepositoryLocation location);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void SaveFilterValues(RepositoryLocation elementLocation, ParameterDefinition parameterDefinition, List<string> selections);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ParameterSearchResultRecord SearchParameterDisplayData(RepositoryLocation parameterLocation, string searchTerm, WebPartContext webPartContext);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ParameterGetRemainingResultRecord GetRemainingParameterDisplayData(RepositoryLocation parameterLocation, WebPartContext webPartContext);

	[DataContractFormat]
	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ParameterSearchResultRecord GetRemainingSearchResults(RepositoryLocation parameterLocation, string searchTerm, WebPartContext webPartContext);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	KpiCollection GetKpisFromScorecard(RepositoryLocation scorecardLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ReportView GetAnalyticReportView(RepositoryLocation analyticReportViewLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	ReportView GetStrategyMapReportView(RepositoryLocation strategyMapReportViewLocation);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	int GetLatestAnalyticReportVersion(Guid analyticReportViewId);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	SettingCollection GetSettings();

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	Setting GetSetting(string key);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	string GetSettingValue(string key);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	void UpdateSettingValue(string key, string value);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	AnnotationSetting GetAnnotationSetting();

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	DependentElementInfo GetDependentElements(List<RepositoryLocation> missingItems);

	[FaultContract(typeof(BpmException))]
	[OperationContract]
	FirstClassElementCollection GetListItems(string listUrl);
}
