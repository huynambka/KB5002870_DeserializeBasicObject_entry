using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[ComVisible(false)]
[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAnalyticsServiceApplication
{
	[OperationContract]
	void SendAnalyticsUsageEventsToEventStore(IList<AnalyticsUsageEvent> entriesList);

	[OperationContract]
	void SendAnalyticsUsageEvents(IList<AnalyticsUsageEvent> entriesList);

	[OperationContract]
	void SendAnalyticsSignals(IList<AnalyticsSignal> signals);

	[OperationContract(Name = "SendAnalyticsSignalsWithArguments")]
	SignalStoreResult SendAnalyticsSignals(IList<AnalyticsSignal> signals, SignalStoreArguments arguments);

	[OperationContract]
	AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId);

	[OperationContract]
	IList<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds);

	[OperationContract]
	AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token);

	[OperationContract]
	string GetQueryTermsForUser(string userName, Guid tenantId, DateTime startTime);

	[OperationContract]
	AnalyticsItemData GetRollupAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, Guid scopeId);

	[OperationContract]
	AnalyticsItemData GetTenantAnalyticsItemData(int eventType, Guid tenantId);

	[OperationContract]
	IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows);

	[OperationContract]
	AnalyticsTenantSettingsData GetRawAnayticsTenantSettings(Guid tenantId);

	[OperationContract]
	void UpsertRawAnalyticsTenantSettings(AnalyticsTenantSettingsData ts);

	[OperationContract]
	AnalyticsTenantSettingsDataBatch GetRawAnalyticsTenantSettingsBatch(int batchSize, Guid lastTenantId);

	[OperationContract]
	AnalyticsTenantConfig GetAnalyticsTenantConfiguration(Guid tenantId);

	[OperationContract]
	AnalyticsEventTypeDefinition GetAnalyticsEventTypeDefinition(Guid tenantId, int eventType);

	[OperationContract]
	IList<AnalyticsEventTypeDefinition> GetAnalyticsEventTypeDefinitions(Guid tenantId, AnalyticsEventTypes filter);

	[OperationContract]
	void DeleteAllUsageDataForTenant(Guid tenantId);

	[OperationContract]
	void DeleteRecommendationsDataForTenant(Guid tenantId);

	[OperationContract]
	void DeleteStandardEventUsageDataForTenant(Guid tenantId, int eventType);

	[OperationContract]
	void DeleteCustomEventUsageDataForTenant(Guid tenantId, Guid appEventTypeId);

	[OperationContract]
	void DeleteStandardEventUsageDataForSite(Guid tenantId, Guid siteId, int eventType);

	[OperationContract]
	void DeleteCustomEventUsageDataForSite(Guid tenantId, Guid siteId, Guid appEventTypeId);
}
