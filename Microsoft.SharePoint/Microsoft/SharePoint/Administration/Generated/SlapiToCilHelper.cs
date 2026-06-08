using System;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B1 RID: 177
	internal static class SlapiToCilHelper
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x00082E54 File Offset: 0x00081054
		public static bool TryConvertEntry(SPLogEventUsageEntry entry, out object result)
		{
			result = null;
			if (entry == null)
			{
				return false;
			}
			if (entry.CustomProperties == null)
			{
				return false;
			}
			if (entry.ParentInstanceName == null)
			{
				return false;
			}
			string parentInstanceName;
			switch (parentInstanceName = entry.ParentInstanceName)
			{
			case "DarkDeployment_FeatureRequest":
				result = new DarkDeployment_FeatureRequest(entry);
				return true;
			case "QueryResultImpression":
				result = new QueryResultImpression(entry);
				return true;
			case "QueryResultImpressionBlock":
				result = new QueryResultImpressionBlock(entry);
				return true;
			case "QueryResultImpressionResult":
				result = new QueryResultImpressionResult(entry);
				return true;
			case "QueryResultPageClick":
				result = new QueryResultPageClick(entry);
				return true;
			case "SearchSettingsPortabilityUsage":
				result = new SearchSettingsPortabilityUsage(entry);
				return true;
			case "SearchResultItemType":
				result = new SearchResultItemType(entry);
				return true;
			case "SPAppDeployment":
				result = new SPAppDeployment(entry);
				return true;
			case "SPSocialActionLog":
				result = new SPSocialActionLog(entry);
				return true;
			case "TenantYammerProvisioningState":
				result = new TenantYammerProvisioningState(entry);
				return true;
			case "UserMappingEvent":
				result = new UserMappingEvent(entry);
				return true;
			case "UserEngagement":
				result = new UserEngagement(entry);
				return true;
			case "SPSocialGetFeed":
				result = new SPSocialGetFeed(entry);
				return true;
			case "SPSocialNewPost":
				result = new SPSocialNewPost(entry);
				return true;
			case "SPSocialLikePost":
				result = new SPSocialLikePost(entry);
				return true;
			case "SPSocialDeletePost":
				result = new SPSocialDeletePost(entry);
				return true;
			case "SPSocialFollowing":
				result = new SPSocialFollowing(entry);
				return true;
			case "SPUserProfilePage":
				result = new SPUserProfilePage(entry);
				return true;
			case "StaticDataUploader":
				result = new StaticDataUploader(entry);
				return true;
			case "QueryBoxInstrumentation":
				result = new QueryBoxInstrumentation(entry);
				return true;
			case "QueryBoxUsage":
				result = new QueryBoxUsage(entry);
				return true;
			case "PeopleSearchInstrumentation":
				result = new PeopleSearchInstrumentation(entry);
				return true;
			case "TouchApp2":
				result = new TouchApp2(entry);
				return true;
			case "YammerPanelWOPIError":
				result = new YammerPanelWOPIError(entry);
				return true;
			case "AnalyticsUsageEntryUserIdMismatch":
				result = new AnalyticsUsageEntryUserIdMismatch(entry);
				return true;
			case "SuiteSearchImpression":
				result = new SuiteSearchImpression(entry);
				return true;
			case "SuiteSearchImpressionBlock":
				result = new SuiteSearchImpressionBlock(entry);
				return true;
			case "SuiteSearchImpressionResult":
				result = new SuiteSearchImpressionResult(entry);
				return true;
			case "SuiteSearchClick":
				result = new SuiteSearchClick(entry);
				return true;
			case "SuiteSearchSmiley":
				result = new SuiteSearchSmiley(entry);
				return true;
			case "ProjectDataAnalytics":
				result = new ProjectDataAnalytics(entry);
				return true;
			case "ProjectDiagnosticAssert":
				result = new ProjectDiagnosticAssert(entry);
				return true;
			case "ProjectDiagnosticTimephasedError":
				result = new ProjectDiagnosticTimephasedError(entry);
				return true;
			case "ProjectDiagnosticTimephased":
				result = new ProjectDiagnosticTimephased(entry);
				return true;
			case "ProjectDataDiagnostics":
				result = new ProjectDataDiagnostics(entry);
				return true;
			case "ProjectPDPInfoLog":
				result = new ProjectPDPInfoLog(entry);
				return true;
			case "ProjectFilterDalPerformanceLog":
				result = new ProjectFilterDalPerformanceLog(entry);
				return true;
			case "ProjectCustomFieldFilterDalPerformanceLog":
				result = new ProjectCustomFieldFilterDalPerformanceLog(entry);
				return true;
			case "ProjectGridQueryLog":
				result = new ProjectGridQueryLog(entry);
				return true;
			case "ProjectQueueDatabaseMonitorPendingJobInfo":
				result = new ProjectQueueDatabaseMonitorPendingJobInfo(entry);
				return true;
			case "ProjectQueueDatabaseMonitorPendingJobInfoWithFarm":
				result = new ProjectQueueDatabaseMonitorPendingJobInfoWithFarm(entry);
				return true;
			case "RUMExtended":
				result = new RUMExtended(entry);
				return true;
			case "RUMAgg":
				result = new RUMAgg(entry);
				return true;
			case "RUMRaw":
				result = new RUMRaw(entry);
				return true;
			case "ReliabilityLog":
				result = new ReliabilityLog(entry);
				return true;
			case "SignalUserStatistics":
				result = new SignalUserStatistics(entry);
				return true;
			case "SignalTypeStatistic":
				result = new SignalTypeStatistic(entry);
				return true;
			case "SignalStoreDatabaseStatistics":
				result = new SignalStoreDatabaseStatistics(entry);
				return true;
			case "QueryBoxDisplay":
				result = new QueryBoxDisplay(entry);
				return true;
			case "MonitoredScopeStatistics":
				result = new MonitoredScopeStatistics(entry);
				return true;
			case "HelpPanelUsage":
				result = new HelpPanelUsage(entry);
				return true;
			case "StackTraceHash":
				result = new StackTraceHash(entry);
				return true;
			case "StackTraceLog":
				result = new StackTraceLog(entry);
				return true;
			case "BcsUsage":
				result = new BcsUsage(entry);
				return true;
			case "PublicExternalContentSummary":
				result = new PublicExternalContentSummary(entry);
				return true;
			case "ProjectLicenseCheckLog":
				result = new ProjectLicenseCheckLog(entry);
				return true;
			case "PulseWeb":
				result = new PulseWeb(entry);
				return true;
			case "ProjectUsageData":
				result = new ProjectUsageData(entry);
				return true;
			case "LightboxView":
				result = new LightboxView(entry);
				return true;
			case "ModifiedSignalsToSignalStore":
				result = new ModifiedSignalsToSignalStore(entry);
				return true;
			case "FarmLevelStatistic":
				result = new FarmLevelStatistic(entry);
				return true;
			case "TenantLevelReportingHistogramStatistic":
				result = new TenantLevelReportingHistogramStatistic(entry);
				return true;
			case "TenantLevelReportingStatistic":
				result = new TenantLevelReportingStatistic(entry);
				return true;
			case "ExperimentSessionMetrics":
				result = new ExperimentSessionMetrics(entry);
				return true;
			case "EventPipelineUsage":
				result = new EventPipelineUsage(entry);
				return true;
			case "YammerPanelCollapseExpand":
				result = new YammerPanelCollapseExpand(entry);
				return true;
			case "LargeFileUploadCallEvent":
				result = new LargeFileUploadCallEvent(entry);
				return true;
			case "LargeFileUploadBrowserEvent":
				result = new LargeFileUploadBrowserEvent(entry);
				return true;
			case "RUMActionDelta":
				result = new RUMActionDelta(entry);
				return true;
			case "DLPLite":
				result = new DLPLite(entry);
				return true;
			case "AnalysisRunStatistics":
				result = new AnalysisRunStatistics(entry);
				return true;
			case "FieldsTrackLog":
				result = new FieldsTrackLog(entry);
				return true;
			case "ABSConciseLog":
				result = new ABSConciseLog(entry);
				return true;
			case "ExperimentTenantMetrics":
				result = new ExperimentTenantMetrics(entry);
				return true;
			case "SPResourceTallyLog":
				result = new SPResourceTallyLog(entry);
				return true;
			case "SPModernGroup":
				result = new SPModernGroup(entry);
				return true;
			case "SPHoldInfo":
				result = new SPHoldInfo(entry);
				return true;
			case "TenantSettingsInfo":
				result = new TenantSettingsInfo(entry);
				return true;
			case "InsertedSignals":
				result = new InsertedSignals(entry);
				return true;
			case "SpoSignalToOls":
				result = new SpoSignalToOls(entry);
				return true;
			case "AccessAppObject":
				result = new AccessAppObject(entry);
				return true;
			case "ErrorAspxLogging":
				result = new ErrorAspxLogging(entry);
				return true;
			case "EgregiousMonitoredScope":
				result = new EgregiousMonitoredScope(entry);
				return true;
			case "NTEventLogEntry":
				result = new NTEventLogEntry(entry);
				return true;
			case "PSCacheLog":
				result = new PSCacheLog(entry);
				return true;
			case "RUMUsage":
				result = new RUMUsage(entry);
				return true;
			case "RUMOne":
				result = new RUMOne(entry);
				return true;
			case "RUMOneErrors":
				result = new RUMOneErrors(entry);
				return true;
			case "PerfEnsureListItemData":
				result = new PerfEnsureListItemData(entry);
				return true;
			case "PerfFileTransfer":
				result = new PerfFileTransfer(entry);
				return true;
			case "FlightingEvent":
				result = new FlightingEvent(entry);
				return true;
			case "NativeFileActivity":
				result = new NativeFileActivity(entry);
				return true;
			case "SPUnifiedAuditEntry":
				result = new SPUnifiedAuditEntry(entry);
				return true;
			case "SPSecuredUnifiedAuditEntry":
				result = new SPSecuredUnifiedAuditEntry(entry);
				return true;
			case "SPUnifiedAuditEntryNonAudit":
				result = new SPUnifiedAuditEntryNonAudit(entry);
				return true;
			case "OfflineOfficeGraphEdge":
				result = new OfflineOfficeGraphEdge(entry);
				return true;
			case "OfflineOfficeGraphQuery":
				result = new OfflineOfficeGraphQuery(entry);
				return true;
			case "SearchTopologyInvocationStatistics":
				result = new SearchTopologyInvocationStatistics(entry);
				return true;
			case "SearchTopologyRemotingStatistics":
				result = new SearchTopologyRemotingStatistics(entry);
				return true;
			case "DLPClassificationResultLog":
				result = new DLPClassificationResultLog(entry);
				return true;
			case "DLPPolicyLog":
				result = new DLPPolicyLog(entry);
				return true;
			case "TaxonomyCacheStatisticsLog":
				result = new TaxonomyCacheStatisticsLog(entry);
				return true;
			case "PJContentDatabaseVersionLog":
				result = new PJContentDatabaseVersionLog(entry);
				return true;
			case "AccessUserFeedback":
				result = new AccessUserFeedback(entry);
				return true;
			case "TenantOfficeGraphSwitch":
				result = new TenantOfficeGraphSwitch(entry);
				return true;
			case "TenantModernSearchSwitch":
				result = new TenantModernSearchSwitch(entry);
				return true;
			case "TenantPraiseSwitch":
				result = new TenantPraiseSwitch(entry);
				return true;
			case "ProjectCircuitBreakerWarmUpLog":
				result = new ProjectCircuitBreakerWarmUpLog(entry);
				return true;
			case "ProjectWindowPerformanceLog":
				result = new ProjectWindowPerformanceLog(entry);
				return true;
			case "DelveEmbedClickLog":
				result = new DelveEmbedClickLog(entry);
				return true;
			case "LongRunningInflightRequests":
				result = new LongRunningInflightRequests(entry);
				return true;
			case "EDiscoveryHoldSnapshotLog":
				result = new EDiscoveryHoldSnapshotLog(entry);
				return true;
			case "RetentionSnapshotLog":
				result = new RetentionSnapshotLog(entry);
				return true;
			case "EdiscoveryHoldUpdateLog":
				result = new EdiscoveryHoldUpdateLog(entry);
				return true;
			case "SCInsightsSharePointLog":
				result = new SCInsightsSharePointLog(entry);
				return true;
			case "PolicyDefinitionLog":
				result = new PolicyDefinitionLog(entry);
				return true;
			case "PolicyRuleDefinitionLog":
				result = new PolicyRuleDefinitionLog(entry);
				return true;
			case "PolicyBindingDefinitionLog":
				result = new PolicyBindingDefinitionLog(entry);
				return true;
			case "IPSubstrateRetentionLog":
				result = new IPSubstrateRetentionLog(entry);
				return true;
			case "AverageResourceUtilizationLog":
				result = new AverageResourceUtilizationLog(entry);
				return true;
			case "TableIndexRowCount":
				result = new TableIndexRowCount(entry);
				return true;
			case "ScheduledInsightsQueryLog":
				result = new ScheduledInsightsQueryLog(entry);
				return true;
			case "SiteSubscriptionPropertyUsageLog":
				result = new SiteSubscriptionPropertyUsageLog(entry);
				return true;
			case "SiteFlagsUsageLog":
				result = new SiteFlagsUsageLog(entry);
				return true;
			case "ExperimentDownloadLog":
				result = new ExperimentDownloadLog(entry);
				return true;
			case "ScheduledRetentionInsightsLog":
				result = new ScheduledRetentionInsightsLog(entry);
				return true;
			case "ScheduledComplianceTagActionInsightsLog":
				result = new ScheduledComplianceTagActionInsightsLog(entry);
				return true;
			case "ActivitySiphonResponseLog":
				result = new ActivitySiphonResponseLog(entry);
				return true;
			case "ActivitySiphonResponseLogNonAudit":
				result = new ActivitySiphonResponseLogNonAudit(entry);
				return true;
			case "ABSLocatorStatsLog":
				result = new ABSLocatorStatsLog(entry);
				return true;
			case "VersionBreakdownLog":
				result = new VersionBreakdownLog(entry);
				return true;
			case "DeletedBlobSizeByPartitionLog":
				result = new DeletedBlobSizeByPartitionLog(entry);
				return true;
			case "UserTenantInstanceLog":
				result = new UserTenantInstanceLog(entry);
				return true;
			case "SprocAttributionByDatabase":
				result = new SprocAttributionByDatabase(entry);
				return true;
			case "SqlServerQueryStats":
				result = new SqlServerQueryStats(entry);
				return true;
			case "SqlClientLog":
				result = new SqlClientLog(entry);
				return true;
			case "CompressionInfoLog":
				result = new CompressionInfoLog(entry);
				return true;
			case "ABPendingDrainsByTypeStats":
				result = new ABPendingDrainsByTypeStats(entry);
				return true;
			case "ComplianceTagWorkloadInfoLog":
				result = new ComplianceTagWorkloadInfoLog(entry);
				return true;
			}
			return false;
		}
	}
}
