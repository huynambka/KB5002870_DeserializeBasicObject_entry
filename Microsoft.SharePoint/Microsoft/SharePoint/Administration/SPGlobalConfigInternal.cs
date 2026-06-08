using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000660 RID: 1632
	internal class SPGlobalConfigInternal
	{
		// Token: 0x040027D3 RID: 10195
		internal const string TAG_Inclusion = "inclusion";

		// Token: 0x040027D4 RID: 10196
		internal const string TAG_Inclusions = "inclusions";

		// Token: 0x040027D5 RID: 10197
		internal const string PROP_AdminPort = "adminport";

		// Token: 0x040027D6 RID: 10198
		internal const string PROP_AdminPortUsesSsl = "adminportusesssl";

		// Token: 0x040027D7 RID: 10199
		internal const string PROP_OldGlobalAdminGroup = "oldglobaladmingroup";

		// Token: 0x040027D8 RID: 10200
		internal const string PROP_GlobalAdminGroup = "globaladmingroup";

		// Token: 0x040027D9 RID: 10201
		internal const string PROP_SSC = "ssc";

		// Token: 0x040027DA RID: 10202
		internal const string PROP_SSC_CONTACT = "ssc-contact";

		// Token: 0x040027DB RID: 10203
		internal const string PROP_HtmlTrOn = "htmltranson";

		// Token: 0x040027DC RID: 10204
		internal const string PROP_HtmlTrLBPath = "htmltranslbpath";

		// Token: 0x040027DD RID: 10205
		internal const string PROP_HtmlTrMaxSize = "htmltransmaxsize";

		// Token: 0x040027DE RID: 10206
		internal const string PROP_HtmlTrMaxCacheSize = "htmltransmaxcachesize";

		// Token: 0x040027DF RID: 10207
		internal const string PROP_HtmlTrTimeout = "htmltranstimeout";

		// Token: 0x040027E0 RID: 10208
		internal const string PROP_DeadWebSendEmail = "delete-web-send-email";

		// Token: 0x040027E1 RID: 10209
		internal const string PROP_DeadWebAutoDelete = "dead-site-auto-delete";

		// Token: 0x040027E2 RID: 10210
		internal const string PROP_DeadWebNotifyAfter = "dead-site-notify-after";

		// Token: 0x040027E3 RID: 10211
		internal const string PROP_DeadWebNumNotifications = "dead-site-num-notifications";

		// Token: 0x040027E4 RID: 10212
		internal const string PROP_DefaultTimeZone = "defaulttimezone";

		// Token: 0x040027E5 RID: 10213
		internal const string PROP_DefaultQuotaTemplate = "defaultquotatemplate";

		// Token: 0x040027E6 RID: 10214
		internal const string PROP_IsCNHosted = "IsCNHosted";

		// Token: 0x040027E7 RID: 10215
		internal const string PROP_DisableNetbiosDomainControllerResolveKey = "disable-netbios-dc-resolve";

		// Token: 0x040027E8 RID: 10216
		internal const string PROP_DisableNetbiosDomainControllerResolveValueTrue = "true";

		// Token: 0x040027E9 RID: 10217
		internal const string PROP_DisableNetbiosDomainControllerResolveValueFalse = "false";

		// Token: 0x040027EA RID: 10218
		internal const string PROP_EmailResolveActiveDirectoryDisableKey = "disable-active-directory-resolve";

		// Token: 0x040027EB RID: 10219
		internal const string PROP_EmailResolveTrustedEnableKey = "enable-trusted-resolve";

		// Token: 0x040027EC RID: 10220
		internal const string PROP_BooleanConfigurationValueTrue = "true";

		// Token: 0x040027ED RID: 10221
		internal const string PROP_BooleanConfigurationValueFalse = "false";

		// Token: 0x040027EE RID: 10222
		internal const string PROP_MaxFilePostSize = "max-file-post-size";

		// Token: 0x040027EF RID: 10223
		internal const string PROP_LargeFileChunkSize = "large-file-chunk-size";

		// Token: 0x040027F0 RID: 10224
		internal const string PROP_AlertsEnabled = "alerts-enabled";

		// Token: 0x040027F1 RID: 10225
		internal const string PROP_AlertsLimited = "alerts-limited";

		// Token: 0x040027F2 RID: 10226
		internal const string PROP_AlertsMaximum = "alerts-maximum";

		// Token: 0x040027F3 RID: 10227
		internal const string PROP_AlertsMaximumQuerySet = "alerts-maximum-query-set";

		// Token: 0x040027F4 RID: 10228
		internal const string PROP_AlertsEventBatchSize = "alerts-event-batch-size";

		// Token: 0x040027F5 RID: 10229
		internal const string PROP_AlertFlags = "alert-flags";

		// Token: 0x040027F6 RID: 10230
		internal const string PROP_JobIncomingEmail = "job-email-delivery";

		// Token: 0x040027F7 RID: 10231
		internal const string PROP_JobPendingDLs = "job-pending-distribution-lists";

		// Token: 0x040027F8 RID: 10232
		internal const string PROP_JobWatsonPolicy = "job-watson-policy";

		// Token: 0x040027F9 RID: 10233
		internal const string PROP_JobSolutionDeployment = "job-solution-deployment";

		// Token: 0x040027FA RID: 10234
		internal const string PROP_JobUpgrade = "job-upgrade";

		// Token: 0x040027FB RID: 10235
		internal const string PROP_JobAntivirus = "job-antivirus";

		// Token: 0x040027FC RID: 10236
		internal const string PROP_JobRerunDiscovery = "job-rerun-discovery";

		// Token: 0x040027FD RID: 10237
		internal const string PROP_JobIncidentDetection = "job-spo-incident-detection";

		// Token: 0x040027FE RID: 10238
		internal const string PROP_TimerInitialSweepInterval = "timer-initial-sweep-interval";

		// Token: 0x040027FF RID: 10239
		internal const string PROP_TimerSweepInterval = "timer-sweep-interval";

		// Token: 0x04002800 RID: 10240
		internal const string PROP_TimerLockRefreshInterval = "timer-lock-refresh-interval";

		// Token: 0x04002801 RID: 10241
		internal const string PROP_TimerLockTimeout = "timer-lock-timeout";

		// Token: 0x04002802 RID: 10242
		internal const string PROP_SecurityValidationEnabled = "securityvalidation-enabled";

		// Token: 0x04002803 RID: 10243
		internal const string PROP_SecurityValidationExpire = "securityvalidation-expire";

		// Token: 0x04002804 RID: 10244
		internal const string PROP_SecurityValidationTimeout = "securityvalidation-timeout";

		// Token: 0x04002805 RID: 10245
		internal const string PROP_TokenTimeout = "token-timeout";

		// Token: 0x04002806 RID: 10246
		internal const string PROP_ConnectionTimeout = "database-connection-timeout";

		// Token: 0x04002807 RID: 10247
		internal const string PROP_CommandTimeout = "database-command-timeout";

		// Token: 0x04002808 RID: 10248
		internal const string PROP_FullTextSearchEnabled = "fulltextsearchenabled";

		// Token: 0x04002809 RID: 10249
		internal const string Yes = "yes";

		// Token: 0x0400280A RID: 10250
		internal const string No = "no";

		// Token: 0x0400280B RID: 10251
		internal const string PROP_AVDownloadScanEnabled = "avdownloadscanenabled";

		// Token: 0x0400280C RID: 10252
		internal const string PROP_AVUploadScanEnabled = "avuploadscanenabled";

		// Token: 0x0400280D RID: 10253
		internal const string PROP_AVCleaningEnabled = "avcleaningenabled";

		// Token: 0x0400280E RID: 10254
		internal const string PROP_AVAllowDownload = "avallowdownload";

		// Token: 0x0400280F RID: 10255
		internal const string PROP_AVTimeout = "avtimeout";

		// Token: 0x04002810 RID: 10256
		internal const string PROP_AVNumberOfThreads = "avnumberofthreads";

		// Token: 0x04002811 RID: 10257
		internal const string PROP_IrmRMSEnabled = "irmrmsenabled";

		// Token: 0x04002812 RID: 10258
		internal const string PROP_IrmAddinsEnabled = "irmaddinsenabled";

		// Token: 0x04002813 RID: 10259
		internal const string PROP_IrmRMSUseAD = "irmrmsusead";

		// Token: 0x04002814 RID: 10260
		internal const string PROP_IrmRMSCertServer = "irmrmscertserver";

		// Token: 0x04002815 RID: 10261
		internal const string PROP_ADAccountCreationMode = "createadaccounts";

		// Token: 0x04002816 RID: 10262
		internal const string PROP_ADAccountDomain = "adaccountdomain";

		// Token: 0x04002817 RID: 10263
		internal const string PROP_ADAccountOU = "adaccountou";

		// Token: 0x04002818 RID: 10264
		internal const string PROP_ADSendEmail = "send-ad-email";

		// Token: 0x04002819 RID: 10265
		internal const string PROP_PresenceEnabled = "presenceenabled";

		// Token: 0x0400281A RID: 10266
		internal const string PROP_ViewStateMachineValidationKey = "viewstatevalidationkey";

		// Token: 0x0400281B RID: 10267
		internal const string PROP_ViewStateMachineDecryptionKey = "viewstatedecryptionkey";

		// Token: 0x0400281C RID: 10268
		internal const string PROP_NewIndicatorCutOff = "days-to-show-new-icon";

		// Token: 0x0400281D RID: 10269
		internal const string PROP_EventHandlersEnabled = "eventhandlersenabled";

		// Token: 0x0400281E RID: 10270
		internal const string PROP_DspEnabled = "data-retrieval-services-enabled";

		// Token: 0x0400281F RID: 10271
		internal const string PROP_DspResponseSize = "data-retrieval-services-response-size";

		// Token: 0x04002820 RID: 10272
		internal const string PROP_DspUpdate = "data-retrieval-services-update";

		// Token: 0x04002821 RID: 10273
		internal const string PROP_DspTimeout = "data-retrieval-services-timeout";

		// Token: 0x04002822 RID: 10274
		internal const string PROP_DspInherit = "data-retrieval-services-inherit";

		// Token: 0x04002823 RID: 10275
		internal const string PROP_OleDbProviderList = "data-retrieval-services-oledb-providers";

		// Token: 0x04002824 RID: 10276
		internal const string PROP_DscEnabled = "data-source-controls-enabled";

		// Token: 0x04002825 RID: 10277
		internal const string PROP_DspEnabledList = "data-retrieval-services-enabled-list";

		// Token: 0x04002826 RID: 10278
		internal const string PROP_DspResponseSizeList = "data-retrieval-services-response-size-list";

		// Token: 0x04002827 RID: 10279
		internal const string PROP_DspUpdateList = "data-retrieval-services-update-list";

		// Token: 0x04002828 RID: 10280
		internal const string PROP_DspTimeoutList = "data-retrieval-services-timeout-list";

		// Token: 0x04002829 RID: 10281
		internal const string PROP_DspEnabledShort = "enabled";

		// Token: 0x0400282A RID: 10282
		internal const string PROP_DspResponseSizeShort = "response-size";

		// Token: 0x0400282B RID: 10283
		internal const string PROP_DspUpdateShort = "update";

		// Token: 0x0400282C RID: 10284
		internal const string PROP_DspTimeoutShort = "timeout";

		// Token: 0x0400282D RID: 10285
		internal const string PROP_DscEnabledShort = "enabled";

		// Token: 0x0400282E RID: 10286
		internal const string PROP_ChangeLogExpirationEnabled = "change-log-expiration-enabled";

		// Token: 0x0400282F RID: 10287
		internal const string PROP_ChangeLogRetentionPeriod = "change-log-retention-period";

		// Token: 0x04002830 RID: 10288
		internal const string PROP_EventLogRetentionPeriod = "event-log-retention-period";

		// Token: 0x04002831 RID: 10289
		internal const string PROP_RecycleBinEnabled = "recycle-bin-enabled";

		// Token: 0x04002832 RID: 10290
		internal const string PROP_RecycleBinCleanupEnabled = "recycle-bin-cleanup-enabled";

		// Token: 0x04002833 RID: 10291
		internal const string PROP_RecycleBinRetentionPeriod = "recycle-bin-retention-period";

		// Token: 0x04002834 RID: 10292
		internal const string PROP_SecondStageRecycleBinQuota = "second-stage-recycle-bin-quota";

		// Token: 0x04002835 RID: 10293
		internal const string PROP_PeoplePickerSearchActiveDirectoryForests = "peoplepicker-searchadforests";

		// Token: 0x04002836 RID: 10294
		internal const string PROP_PeoplePickerActiveDirectoryCustomQuery = "peoplepicker-searchadcustomquery";

		// Token: 0x04002837 RID: 10295
		internal const string PROP_PeoplePickerActiveDirectoryCustomFilter = "peoplepicker-searchadcustomfilter";

		// Token: 0x04002838 RID: 10296
		internal const string PROP_PeoplePickerOnlySearchWithinSiteCollection = "peoplepicker-onlysearchwithinsitecollection";

		// Token: 0x04002839 RID: 10297
		internal const string PROP_PeoplePickerPeopleEditorOnlyResolveWithinSiteCollection = "peoplepicker-peopleeditoronlyresolvewithinsitecollection";

		// Token: 0x0400283A RID: 10298
		internal const string PROP_PeoplePickerDistributionListSearchDomains = "peoplepicker-distributionlistsearchdomains";

		// Token: 0x0400283B RID: 10299
		internal const string PROP_PeoplePickerActiveDirectorySearchTimeout = "peoplepicker-activedirectorysearchtimeout";

		// Token: 0x0400283C RID: 10300
		internal const string PROP_PeoplePickerNoWindowsAccountsForNonWindowsAuthenticationMode = "peoplepicker-nowindowsaccountsfornonwindowsauthenticationmode";

		// Token: 0x0400283D RID: 10301
		internal const string PROP_PeoplePickerServiceAccountDirectoryPaths = "peoplepicker-serviceaccountdirectorypaths";

		// Token: 0x0400283E RID: 10302
		internal const string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

		// Token: 0x0400283F RID: 10303
		internal const string PROP_AuditGlobalMask = "auditing-global-mask";

		// Token: 0x04002840 RID: 10304
		internal const string PROP_MinTimeBetweenSyncs = "min-time-between-syncs";

		// Token: 0x04002841 RID: 10305
		internal const string PROP_RecommendedTimeBetweenSyncs = "recommended-time-between-syncs";

		// Token: 0x04002842 RID: 10306
		internal const string PROP_MaxBulkDocumentSyncSize = "max-bulk-document-sync-size";

		// Token: 0x04002843 RID: 10307
		internal const string PROP_MaxRecommendedEmbeddedFileSize = "max-recommended-embedded-file-size";

		// Token: 0x04002844 RID: 10308
		internal const string PROP_DefaultZoneOutgoingUrl = "defaultzoneoutgoingurl";

		// Token: 0x04002845 RID: 10309
		internal const string PROP_IntranetZoneOutgoingUrl = "intranetzoneoutgoingurl";

		// Token: 0x04002846 RID: 10310
		internal const string PROP_InternetZoneOutgoingUrl = "internetzoneoutgoingurl";

		// Token: 0x04002847 RID: 10311
		internal const string PROP_ExtranetZoneOutgoingUrl = "extranetzoneoutgoingurl";

		// Token: 0x04002848 RID: 10312
		internal const string PROP_CustomZoneOutgoingUrl = "customzoneoutgoingurl";

		// Token: 0x04002849 RID: 10313
		internal const string PROP_WorkflowCPUThrottle = "workflow-cpu-throttle";

		// Token: 0x0400284A RID: 10314
		internal const string PROP_WorkflowTimerJobCPUThrottle = "workflow-timerjob-cpu-throttle";

		// Token: 0x0400284B RID: 10315
		internal const string PROP_WorkflowEventDeliveryBatchSize = "workflow-eventdelivery-batchsize";

		// Token: 0x0400284C RID: 10316
		internal const string PROP_WorkflowEventDeliveryThrottle = "workflow-eventdelivery-throttle";

		// Token: 0x0400284D RID: 10317
		internal const string PROP_WorkflowTimeoutMinutes = "workflow-eventdelivery-timeout";

		// Token: 0x0400284E RID: 10318
		internal const string PROP_WorkItemEventDeliveryBatchSize = "workitem-eventdelivery-batchsize";

		// Token: 0x0400284F RID: 10319
		internal const string PROP_WorkItemEventDeliveryThrottle = "workitem-eventdelivery-throttle";

		// Token: 0x04002850 RID: 10320
		internal const string PROP_QueryResultMax = "query-maximumresult";

		// Token: 0x04002851 RID: 10321
		internal const string PROP_ClientQueryMaxResourcesPerRequest = "clientcallablesettings-maxresourceperrequest";

		// Token: 0x04002852 RID: 10322
		internal const string PROP_ClientQueryMaxObjectPaths = "clientcallablesettings-maxobjectpaths";

		// Token: 0x04002853 RID: 10323
		internal const string PROP_ClientQueryEnableStackTrace = "clientcallablesettings-enablestacktrace";
	}
}
