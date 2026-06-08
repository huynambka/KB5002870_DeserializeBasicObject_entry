using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007DE RID: 2014
	internal sealed class SPConstants
	{
		// Token: 0x0400303E RID: 12350
		internal const string CellStorageCaller = "CellStorageCaller";

		// Token: 0x0400303F RID: 12351
		internal const string CellStorageCallerCobalt = "Cobalt";

		// Token: 0x04003040 RID: 12352
		internal const string CellStorageCallerWAC = "WAC";

		// Token: 0x04003041 RID: 12353
		internal const string CobaltRequestUsageDataKey = "CobaltRequestUsageData";

		// Token: 0x04003042 RID: 12354
		internal const string RequestUsagePerfNetworkKey = "PerfNetInfo";

		// Token: 0x04003043 RID: 12355
		internal const string FileSyncRequestDataKey = "FileSyncRequestData";

		// Token: 0x04003044 RID: 12356
		internal const string FileSyncResponseDataKey = "FileSyncResponseData";

		// Token: 0x04003045 RID: 12357
		internal const string WopiRequestKey = "WopiRequest";

		// Token: 0x04003046 RID: 12358
		internal const string CompleteRequestWasCalledKey = "CompleteRequestWasCalled";

		// Token: 0x04003047 RID: 12359
		internal const string PerfStatsResponseWriteDurationMs = "RWD";

		// Token: 0x04003048 RID: 12360
		internal const string PerfStatsResponseAsyncWriteDurationMs = "AWD";

		// Token: 0x04003049 RID: 12361
		internal const string PerfStatsResponseNonOverlappedWriteDurationMs = "NWD";

		// Token: 0x0400304A RID: 12362
		internal const string PerfStatsCobaltStreamReadDurationMs = "CRD";

		// Token: 0x0400304B RID: 12363
		internal const string PerfStatsCobaltStreamNonOveralppedReadDurationMs = "NRD";

		// Token: 0x0400304C RID: 12364
		internal const string PerfStatsBytesWrittenToClient = "BWTC";

		// Token: 0x0400304D RID: 12365
		internal const string PerfStatsFillJunkArrayDurationMs = "FAD";

		// Token: 0x0400304E RID: 12366
		internal const string PerfStatsPerformanceTrace = "PFT";

		// Token: 0x0400304F RID: 12367
		internal const string PerfStatsFirstByteReadDurationMs = "FRD";

		// Token: 0x04003050 RID: 12368
		internal const string PerfStatsFirstByteWrittenDurationMs = "FWD";

		// Token: 0x04003051 RID: 12369
		internal const string PerfStatsParallelUploadMetrics = "PUM";

		// Token: 0x04003052 RID: 12370
		internal const string PrefetchStreamItem = "prefetchStream";

		// Token: 0x04003053 RID: 12371
		internal const string PrefetchDisposeStreamItem = "prefetchStreamToDispose";

		// Token: 0x04003054 RID: 12372
		internal const string PerfStatsRequestTimelineMs = "requestTimelineMs";

		// Token: 0x04003055 RID: 12373
		internal const string PerfStatsRequestTimelineForModules = "requestTimeForModules";

		// Token: 0x04003056 RID: 12374
		internal const string ApplicationName = "Microsoft SharePoint Foundation";

		// Token: 0x04003057 RID: 12375
		internal const string ApplicationNameShort = "SharePoint Foundation";

		// Token: 0x04003058 RID: 12376
		internal const string ApplicationVersion = "2010";

		// Token: 0x04003059 RID: 12377
		internal const string IisInstanceIdKey = "INSTANCE_ID";

		// Token: 0x0400305A RID: 12378
		internal const int InvalidIisInstanceId = -1;

		// Token: 0x0400305B RID: 12379
		internal const int InvalidZoneId = -1;

		// Token: 0x0400305C RID: 12380
		internal const int DefaultOrphanedODBSitesRetention = 30;

		// Token: 0x0400305D RID: 12381
		internal const int MaxOrphanedODBSitesRetention = 3650;

		// Token: 0x0400305E RID: 12382
		internal const string CredentialValueName = "CredentialKeyDPEnt";

		// Token: 0x0400305F RID: 12383
		internal const string CredentialValueNameNoEntropy = "CredentialKeyDP";

		// Token: 0x04003060 RID: 12384
		internal const string CredentialValueNameOld = "CredentialKey";

		// Token: 0x04003061 RID: 12385
		internal const string RequestFromAstoria = "Microsoft.SharePoint.Linq.DataService";

		// Token: 0x04003062 RID: 12386
		internal const string EndpointPathAndQuery = "Microsoft.SharePoint.Linq.DataService.OriginalPathAndQuery";

		// Token: 0x04003063 RID: 12387
		internal const int MaxTPTextLength = 255;

		// Token: 0x04003064 RID: 12388
		internal const int VServerFriendlyNameMaxLength = 64;

		// Token: 0x04003065 RID: 12389
		internal const int MappedUrlPrefixMaxLength = 256;

		// Token: 0x04003066 RID: 12390
		internal const int CharsetEncodingMaxLength = 128;

		// Token: 0x04003067 RID: 12391
		internal const int TimerJobNameMaxLength = 255;

		// Token: 0x04003068 RID: 12392
		internal const int TimerWebAppNameMaxLength = 255;

		// Token: 0x04003069 RID: 12393
		internal const int TimerErrorMessageMaxLength = 1000;

		// Token: 0x0400306A RID: 12394
		internal const int TimerDatabaseNameMaxLength = 128;

		// Token: 0x0400306B RID: 12395
		internal const string FarmUserKey = "WSSFarmUser";

		// Token: 0x0400306C RID: 12396
		internal const string FarmPasswordKey = "WSSFarmPassword";

		// Token: 0x0400306D RID: 12397
		internal const string WMSDEInstanceName = "Sharepoint";

		// Token: 0x0400306E RID: 12398
		internal const string WYukonInstanceName = "Microsoft##SSEE";

		// Token: 0x0400306F RID: 12399
		internal const string WYukonDataSource = "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query";

		// Token: 0x04003070 RID: 12400
		internal const string DatabaseOwnerRole = "db_owner";

		// Token: 0x04003071 RID: 12401
		internal const string DatabaseAccessAdminRole = "db_accessadmin";

		// Token: 0x04003072 RID: 12402
		internal const string SPReadOnlyRole = "SPReadOnly";

		// Token: 0x04003073 RID: 12403
		internal const string SPDataAccessRole = "SPDataAccess";

		// Token: 0x04003074 RID: 12404
		internal const string SPDataAdminRole = "SPDataAdmin";

		// Token: 0x04003075 RID: 12405
		internal const string SPSchemaAdminRole = "SPSchemaAdmin";

		// Token: 0x04003076 RID: 12406
		internal const string SPServerAdminRole = "SPServerAdmin";

		// Token: 0x04003077 RID: 12407
		internal const int DeletedConcurrencyError = 50002;

		// Token: 0x04003078 RID: 12408
		internal const int UpdatedConcurrencyError = 50003;

		// Token: 0x04003079 RID: 12409
		internal const int NotLockOwnerError = 50004;

		// Token: 0x0400307A RID: 12410
		internal const int DatabaseCapacityError = 50005;

		// Token: 0x0400307B RID: 12411
		internal const int DuplicateNoZoneUrlError = 50101;

		// Token: 0x0400307C RID: 12412
		internal const int DuplicateIntranetUrlError = 50102;

		// Token: 0x0400307D RID: 12413
		internal const int DuplicateExtranetUrlError = 50103;

		// Token: 0x0400307E RID: 12414
		internal const int DuplicateCustomUrlError = 50104;

		// Token: 0x0400307F RID: 12415
		internal const int ClassGuidsOutOfSync = 50105;

		// Token: 0x04003080 RID: 12416
		internal const int ZoneMaxValue = 4;

		// Token: 0x04003081 RID: 12417
		internal const string V2PropertiesKey = "V2Properties";

		// Token: 0x04003082 RID: 12418
		internal const string V2UsedHostHeaderModeKey = "V2UsedHostHeaderMode";

		// Token: 0x04003083 RID: 12419
		internal const int DefaultScriptCommandTimeout = 300;

		// Token: 0x04003084 RID: 12420
		internal const int DefaultTokenTimeOutInMinutes = 1440;

		// Token: 0x04003085 RID: 12421
		internal const int DefaultDynamicClaimCacheTimeOutInMinutes = 5;

		// Token: 0x04003086 RID: 12422
		internal const uint DefaultSiteMasterValidationIntervalInHours = 24U;

		// Token: 0x04003087 RID: 12423
		internal const uint MaxTenantStoreValueLength = 100000U;

		// Token: 0x04003088 RID: 12424
		internal const uint MaxSiteSubscriptionSettingsValueLength = 5000U;

		// Token: 0x04003089 RID: 12425
		internal const int WorkflowCPUThrottle = 70;

		// Token: 0x0400308A RID: 12426
		internal const int WorkflowEventDeliveryBatchSize = 100;

		// Token: 0x0400308B RID: 12427
		internal const int WorkflowEventDeliveryThrottle = 15;

		// Token: 0x0400308C RID: 12428
		internal const int WorkflowTimeoutMinutes = 5;

		// Token: 0x0400308D RID: 12429
		internal const int DefaultDaysBeforeExpiryToChangePassword = 2;

		// Token: 0x0400308E RID: 12430
		internal const int DefaultDaysBeforeChangeToEmail = 5;

		// Token: 0x0400308F RID: 12431
		internal const int DefaultPasswordChangeGuardTime = 45;

		// Token: 0x04003090 RID: 12432
		internal const int DefaultMaxTriesToChangePassword = 5;

		// Token: 0x04003091 RID: 12433
		internal const int DefaultDaysBeforePasswordExpirationToSendEmail = 10;

		// Token: 0x04003092 RID: 12434
		internal const int DefaultWorkItemBatchSize = 100;

		// Token: 0x04003093 RID: 12435
		internal const int DefaultWorkItemThrottle = 0;

		// Token: 0x04003094 RID: 12436
		internal const int DefaultSqlCommandTimeout = 0;

		// Token: 0x04003095 RID: 12437
		internal const int DefaultMaxItemsPerThrottledOperation = 5000;

		// Token: 0x04003096 RID: 12438
		internal const int AllowedMinimumItemsPerThrottledOperation = 2000;

		// Token: 0x04003097 RID: 12439
		internal const int DefaultMaxItemsPerThrottledOperationOverride = 20000;

		// Token: 0x04003098 RID: 12440
		internal const int DefaultMaximumQueryLookupFields = 12;

		// Token: 0x04003099 RID: 12441
		internal const int DefaultMaxListItemRowStorage = 1;

		// Token: 0x0400309A RID: 12442
		internal const int DefaultCascadeDeleteMaximumItemLimit = 1000;

		// Token: 0x0400309B RID: 12443
		internal const int DefaultCascadeDeleteTimeoutMultiplier = 120;

		// Token: 0x0400309C RID: 12444
		internal const double DefaultWarningAndMaximumRatio = 0.6;

		// Token: 0x0400309D RID: 12445
		internal const int DefaultWarningListItems = 3000;

		// Token: 0x0400309E RID: 12446
		internal const uint DefaultUnThrottleWindowStartHour = 22U;

		// Token: 0x0400309F RID: 12447
		internal const uint DefaultUpgradeReminderDelay = 30U;

		// Token: 0x040030A0 RID: 12448
		internal const string DefaultFormTemplate = "ListForm";

		// Token: 0x040030A1 RID: 12449
		internal const string DefaultCSRFormTemplate = "CSRListForm";

		// Token: 0x040030A2 RID: 12450
		internal const int MaximumFileSizeDefault = 10240;

		// Token: 0x040030A3 RID: 12451
		internal const int LargeObjectCLRSize = 64320;

		// Token: 0x040030A4 RID: 12452
		internal const int LargeFileSQLSize = 5209920;

		// Token: 0x040030A5 RID: 12453
		internal const int SQLLockEscalateLimit = 4500;

		// Token: 0x040030A6 RID: 12454
		internal const int FileReadChunkSize = 64320;

		// Token: 0x040030A7 RID: 12455
		internal const int FileWriteChunkSize = 64320;

		// Token: 0x040030A8 RID: 12456
		internal const int MaxFileWriteChunkSize = 2097152;

		// Token: 0x040030A9 RID: 12457
		internal const int PreviewParitionMaxFileSizeForSQLWrite = 262144;

		// Token: 0x040030AA RID: 12458
		internal const int FileStreamMinDrainSize = 0;

		// Token: 0x040030AB RID: 12459
		internal const int FileStreamMaxDrainSize = 62914560;

		// Token: 0x040030AC RID: 12460
		internal const int FileDrainMaxBytesPerSecond = 4473924;

		// Token: 0x040030AD RID: 12461
		internal const int DrainingBatchSize = 60;

		// Token: 0x040030AE RID: 12462
		internal const int DrainTimeout = 60000;

		// Token: 0x040030AF RID: 12463
		internal const int DrainVerifyDOP = 10;

		// Token: 0x040030B0 RID: 12464
		internal const long DrainMemoryUsage = 314572800L;

		// Token: 0x040030B1 RID: 12465
		internal const long FeatureCacheHighWaterMark = 10485760L;

		// Token: 0x040030B2 RID: 12466
		internal const long FeatureCacheLowWaterMark = 5242880L;

		// Token: 0x040030B3 RID: 12467
		internal const int FeatureCacheTrimInterval = 180000;

		// Token: 0x040030B4 RID: 12468
		internal const string BrowserUserAgent = "Mozilla";

		// Token: 0x040030B5 RID: 12469
		internal const string OServerRootRegistryKey = "Software\\Microsoft\\Office Server\\16.0";

		// Token: 0x040030B6 RID: 12470
		internal const string InstallPathRootRegistryKeyName = "InstallPathRoot";

		// Token: 0x040030B7 RID: 12471
		internal const string WSSRootRegistryKey = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

		// Token: 0x040030B8 RID: 12472
		internal const string ServicesRegistryKeyName = "Services";

		// Token: 0x040030B9 RID: 12473
		internal const string ServiceProxiesRegistryKeyName = "ServiceProxies";

		// Token: 0x040030BA RID: 12474
		internal const string SolutionIdRegistryName = "SolutionId";

		// Token: 0x040030BB RID: 12475
		internal const string ServiceNameRegistryName = "ServiceName";

		// Token: 0x040030BC RID: 12476
		internal const string ServiceInstanceNameRegistryName = "ServiceInstanceName";

		// Token: 0x040030BD RID: 12477
		internal const string ServiceProxyNameRegistryName = "ServiceProxyName";

		// Token: 0x040030BE RID: 12478
		internal const string AssemblyQualifiedNameRegistryName = "AssemblyQualifiedName";

		// Token: 0x040030BF RID: 12479
		internal const string ComponentsToRegisterRegistryName = "ComponentsToRegister";

		// Token: 0x040030C0 RID: 12480
		internal const string SecurityRegistryKeyName = "ResourcesToSecure";

		// Token: 0x040030C1 RID: 12481
		internal const string ResourceTypeRegistryName = "ResourceType";

		// Token: 0x040030C2 RID: 12482
		internal const string ResourceNameRegistryName = "ResourceName";

		// Token: 0x040030C3 RID: 12483
		internal const string SecurityGroupRegistryName = "SecurityGroup";

		// Token: 0x040030C4 RID: 12484
		internal const string PermissionsRegistryName = "Permissions";

		// Token: 0x040030C5 RID: 12485
		internal const string SingleBoxOnlyRegistryName = "SingleBoxOnly";

		// Token: 0x040030C6 RID: 12486
		internal const string DataPathRegistryName = "DataPath";

		// Token: 0x040030C7 RID: 12487
		internal const int SqlServerAndInstanceMaxLength = 135;

		// Token: 0x040030C8 RID: 12488
		internal const int SqlDatabaseNameMaxLength = 128;

		// Token: 0x040030C9 RID: 12489
		internal const int SqlLoginMaxLength = 128;

		// Token: 0x040030CA RID: 12490
		internal const int SqlPasswordMaxLength = 128;

		// Token: 0x040030CB RID: 12491
		internal const string AuthTypeIisServerVariable = "AUTH_TYPE";

		// Token: 0x040030CC RID: 12492
		internal const string AuthUserIisServerVariable = "AUTH_USER";

		// Token: 0x040030CD RID: 12493
		internal const string AuthForceWindowsModeIisServerVariable = "AUTH_FORCE_WINDOWS_MODE";

		// Token: 0x040030CE RID: 12494
		internal const string AuthForceWindowsModeIgnoreCacheIisServerVariable = "AUTH_FORCE_WINDOWS_MODE_NOCACHE";

		// Token: 0x040030CF RID: 12495
		internal const string HttpAuthorizationIisServerVariable = "HTTP_AUTHORIZATION";

		// Token: 0x040030D0 RID: 12496
		internal const string QueryStringIisServerVariable = "QUERY_STRING";

		// Token: 0x040030D1 RID: 12497
		internal const string LogonUserIisServerVariable = "LOGON_USER";

		// Token: 0x040030D2 RID: 12498
		internal const string RemotePortIisServerVariable = "REMOTE_PORT";

		// Token: 0x040030D3 RID: 12499
		internal const string ForcedAuthenticationForCacheIisItem = "ForcedSignout";

		// Token: 0x040030D4 RID: 12500
		internal const string HttpSessionStateIdKey = "HttpSessionState.SessionID";

		// Token: 0x040030D5 RID: 12501
		internal const string CurrentThreadUserLoginKey = "SPThreadContext.UserLogin";

		// Token: 0x040030D6 RID: 12502
		internal const string CurrentThreadUserKey = "SPThreadContext.UserKey";

		// Token: 0x040030D7 RID: 12503
		internal const string CurrentThreadShrinkMessageKey = "SPThreadContext.ShrinkMessageKey";

		// Token: 0x040030D8 RID: 12504
		internal const string BrowserCEIPEnabledProperty = "BSqmEnabled";

		// Token: 0x040030D9 RID: 12505
		internal const int CoauthoringMinAuthors = 2;

		// Token: 0x040030DA RID: 12506
		internal const int CoauthoringMaxAuthors = 99;

		// Token: 0x040030DB RID: 12507
		internal const int DefaultCoauthoringVersionPeriod = 30;

		// Token: 0x040030DC RID: 12508
		internal const string NoRibbonRenderProperty = "x-noribbon";

		// Token: 0x040030DD RID: 12509
		internal const string Header_MinimizeProcessing = "x-minimizeprocessing";

		// Token: 0x040030DE RID: 12510
		internal const string SiteCollectionPlaceHolder = "~sitecollection";

		// Token: 0x040030DF RID: 12511
		internal const string SitePlaceHolder = "~site";

		// Token: 0x040030E0 RID: 12512
		internal const int DefaultRefCountTrackingMaxCallStacks = 32;

		// Token: 0x040030E1 RID: 12513
		internal const int DefaultSMTPTimeoutInSeconds = 90;

		// Token: 0x040030E2 RID: 12514
		internal const string ContentAppPermissionProviderTypeId = "f81d8446-53a4-4752-a2d4-834f87a2e267";

		// Token: 0x040030E3 RID: 12515
		internal const string BdcConnectionAppPermissionProviderTypeId = "387db76f-037d-489b-b8f7-905ccf8adb9c";

		// Token: 0x040030E4 RID: 12516
		internal const string LayoutsRoot = "/_layouts/";

		// Token: 0x040030E5 RID: 12517
		internal const string LayoutsRootRelative = "_layouts/";

		// Token: 0x040030E6 RID: 12518
		internal const string ControlTemplates = "_controltemplates";

		// Token: 0x040030E7 RID: 12519
		internal const string ControlTemplatesRootRelative = "_controltemplates/";

		// Token: 0x040030E8 RID: 12520
		internal const string ControlTemplatesRoot = "/_controltemplates/";

		// Token: 0x040030E9 RID: 12521
		public const long MaxSiteQuotaMB = 26214400L;

		// Token: 0x040030EA RID: 12522
		public const long MaxSiteQuotaWarningMB = 25574400L;

		// Token: 0x040030EB RID: 12523
		internal const long MaxODBSiteQuotaMB = 5242880L;

		// Token: 0x040030EC RID: 12524
		internal const long BytesInMB = 1048576L;

		// Token: 0x040030ED RID: 12525
		internal const long MaxSiteQuotaBytes = 27487790694400L;

		// Token: 0x040030EE RID: 12526
		internal const long MaxSiteQuotaWarningBytes = 26816702054400L;

		// Token: 0x040030EF RID: 12527
		internal const int MaxDomainNameSize = 255;

		// Token: 0x040030F0 RID: 12528
		internal const string ContextInfoRESTfulRequestAlias = "contextinfo";

		// Token: 0x040030F1 RID: 12529
		internal const string SampleUrlWeb = "{apiroot}/web";

		// Token: 0x040030F2 RID: 12530
		internal const string SampleUrlListCollection = "{apiroot}/web/lists";

		// Token: 0x040030F3 RID: 12531
		internal const string SampleUrlList = "{apiroot}/web/lists({listid})";

		// Token: 0x040030F4 RID: 12532
		internal const string SampleUrlSite = "{apiroot}/site";

		// Token: 0x040030F5 RID: 12533
		internal const string SampleUrlWorkflowTemplateCollection = "{apiroot}/web/workflowtemplates";

		// Token: 0x040030F6 RID: 12534
		internal const string SampleUrlWorkflowTemplate = "{apiroot}/web/workflowtemplates({workflowtemplateid})";

		// Token: 0x040030F7 RID: 12535
		internal const string SampleUrlNavigationNodeCollection = "{apiroot}/web/navigation/quicklaunch";

		// Token: 0x040030F8 RID: 12536
		internal const string SampleUrlNavigationNode = "{apiroot}/web/navigation/getnodebyid({navigationnodeid})";

		// Token: 0x040030F9 RID: 12537
		internal const string SampleUrlNavigation = "{apiroot}/web/navigation";

		// Token: 0x040030FA RID: 12538
		internal const string SampleUrlWebTemplateCollection = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})";

		// Token: 0x040030FB RID: 12539
		internal const string SampleUrlWebTemplate = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})/getbyname({templatename})";

		// Token: 0x040030FC RID: 12540
		internal const string SampleUrlMigrationJobStatus = "{apiroot}/migration/GetMigrationJobStatus(({JobId})";

		// Token: 0x040030FD RID: 12541
		internal const string SampleUrlMigrationJobStatusCollection = "{apiroot}/migration/GetMigrationJobStatus(({JobId})";

		// Token: 0x040030FE RID: 12542
		internal const string SampleUrlLimitedWebPartManager = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})";

		// Token: 0x040030FF RID: 12543
		internal const string SampleUrlUtility = "{apiroot}/SP_Utilities_Utility";

		// Token: 0x04003100 RID: 12544
		internal const string SampleUrlWebProxy = "{apiroot}/SP_WebProxy";

		// Token: 0x04003101 RID: 12545
		internal const string SampleUrlWebPartDefinitionCollection = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts";

		// Token: 0x04003102 RID: 12546
		internal const string SampleUrlWebPartDefinition = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts/getbyid({webpartdefid})";

		// Token: 0x04003103 RID: 12547
		internal const string SampleUrlWebInformationCollection = "{apiroot}/web/WebInfos";

		// Token: 0x04003104 RID: 12548
		internal const string SampleUrlWebInformation = "{apiroot}/web/webinfos({webid})";

		// Token: 0x04003105 RID: 12549
		internal const string SampleUrlViewCollection = "{apiroot}/web/lists({listid})/Views";

		// Token: 0x04003106 RID: 12550
		internal const string SampleUrlView = "{apiroot}/web/lists({listid})/Views({viewid})";

		// Token: 0x04003107 RID: 12551
		internal const string SampleUrlViewFieldCollection = "{apiroot}/web/lists({listid})/Views({viewid})/ViewFields";

		// Token: 0x04003108 RID: 12552
		internal const string SampleUrlGroupCollection = "{apiroot}/web/sitegroups";

		// Token: 0x04003109 RID: 12553
		internal const string SampleUrlGroup = "{apiroot}/web/sitegroups({groupid})";

		// Token: 0x0400310A RID: 12554
		internal const string SampleUrlUserCollection = "{apiroot}/web/sitegroups({groupid})/users";

		// Token: 0x0400310B RID: 12555
		internal const string SampleUrlUser = "{apiroot}/web/sitegroups({groupid})/users({loginname})";

		// Token: 0x0400310C RID: 12556
		internal const string SampleUrlUserCustomActionCollection = "{apiroot}/web/UserCustomActions";

		// Token: 0x0400310D RID: 12557
		internal const string SampleUrlUserCustomAction = "{apiroot}/web/UserCustomActions({usercustomactionid})";

		// Token: 0x0400310E RID: 12558
		internal const string SampleUrlRegionalSettings = "{apiroot}/web/RegionalSettings";

		// Token: 0x0400310F RID: 12559
		internal const string SampleUrlTimeZoneCollection = "{apiroot}/web/RegionalSettings/TimeZones";

		// Token: 0x04003110 RID: 12560
		internal const string SampleUrlTimeZone = "{apiroot}/web/RegionalSettings/TimeZones({timzoneid})";

		// Token: 0x04003111 RID: 12561
		internal const string SampleUrlThemeInfo = "{apiroot}/web/ThemeInfo";

		// Token: 0x04003112 RID: 12562
		internal const string SampleUrlListTemplateCollection = "{apiroot}/web/ListTemplates";

		// Token: 0x04003113 RID: 12563
		internal const string SampleUrlListTemplate = "{apiroot}/web/ListTemplates({templatename})";

		// Token: 0x04003114 RID: 12564
		internal const string SampleUrlSiteUpgradeInfo = "{apiroot}/site/UpgradeInfo";

		// Token: 0x04003115 RID: 12565
		internal const string SampleUrlRoleDefinitionCollection = "{apiroot}/web/roledefinitions";

		// Token: 0x04003116 RID: 12566
		internal const string SampleUrlRoleDefinition = "{apiroot}/web/roledefinitions({roledefinitionid})";

		// Token: 0x04003117 RID: 12567
		internal const string SampleUrlRoleAssignmentCollection = "{apiroot}/web/RoleAssignments";

		// Token: 0x04003118 RID: 12568
		internal const string SampleUrlRoleAssignment = "{apiroot}/web/RoleAssignments({principalid})";

		// Token: 0x04003119 RID: 12569
		internal const string SampleUrlRoleDefinitionBindingCollection = "{apiroot}/web/RoleAssignments({principalid})/RoleDefinitionBindings";

		// Token: 0x0400311A RID: 12570
		internal const string SampleUrlRelatedFieldCollection = "{apiroot}/web/lists({listid})/GetRelatedFields()";

		// Token: 0x0400311B RID: 12571
		internal const string SampleUrlRelatedField = "{apiroot}/web/lists({listid})/GetRelatedFields()/GetByFieldId({fieldid})";

		// Token: 0x0400311C RID: 12572
		internal const string SampleUrlRecycleBinItemCollection = "{apiroot}/web/RecycleBin";

		// Token: 0x0400311D RID: 12573
		internal const string SampleUrlRecycleBinItem = "{apiroot}/web/RecycleBin({recyclebinitemid})";

		// Token: 0x0400311E RID: 12574
		internal const string SampleUrlPropertyValues = "{apiroot}/web/AllProperties";

		// Token: 0x0400311F RID: 12575
		internal const string SampleUrlListItemCollection = "{apiroot}/web/lists({listid})/getitems({query})";

		// Token: 0x04003120 RID: 12576
		internal const string SampleUrlListItemEntityCollection = "{apiroot}/web/lists({listid})/items";

		// Token: 0x04003121 RID: 12577
		internal const string SampleUrlListItem = "{apiroot}/web/lists({listid})/items({itemid})";

		// Token: 0x04003122 RID: 12578
		internal const string SampleUrlSererSettings = "{apiroot}/sp_serversettings";

		// Token: 0x04003123 RID: 12579
		internal const string SampleUrlLanguage = "{apiroot}/sp_serversettings.getglobalinstalledlanguages({compatibilitylevel})";

		// Token: 0x04003124 RID: 12580
		internal const string SampleUrlInformationRightsManagementSettings = "{apiroot}/web/lists({listid})/InformationRightsManagementSettings";

		// Token: 0x04003125 RID: 12581
		internal const string SampleUrlInformationRightsManagementFileSettings = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/InformationRightsManagementSettings";

		// Token: 0x04003126 RID: 12582
		internal const string SampleUrlFormCollection = "{apiroot}/web/lists({listid})/forms";

		// Token: 0x04003127 RID: 12583
		internal const string SampleUrlForm = "{apiroot}/web/lists({listid})/forms({formid})";

		// Token: 0x04003128 RID: 12584
		internal const string SampleUrlFolderCollection = "{apiroot}/web/folders";

		// Token: 0x04003129 RID: 12585
		internal const string SampleUrlFolder = "{apiroot}/web/folders/getbyurl({folderrelativeurl})";

		// Token: 0x0400312A RID: 12586
		internal const string SampleUrlFileCollection = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files";

		// Token: 0x0400312B RID: 12587
		internal const string SampleUrlFile = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})";

		// Token: 0x0400312C RID: 12588
		internal const string SampleUrlFileVersionCollection = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions";

		// Token: 0x0400312D RID: 12589
		internal const string SampleUrlFileVersion = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/versions({versionid})";

		// Token: 0x0400312E RID: 12590
		internal const string SampleUrlFieldStringValues = "{apiroot}/web/lists({listid})/items({itemid})/fieldvaluesashtml";

		// Token: 0x0400312F RID: 12591
		internal const string SampleUrlFieldCollection = "{apiroot}/web/lists({listid})/fields";

		// Token: 0x04003130 RID: 12592
		internal const string SampleUrlField = "{apiroot}/web/lists({listid})/fields({fieldid})";

		// Token: 0x04003131 RID: 12593
		internal const string SampleUrlFeatureCollection = "{apiroot}/web/features";

		// Token: 0x04003132 RID: 12594
		internal const string SampleUrlFeature = "{apiroot}/web/features({featureid})";

		// Token: 0x04003133 RID: 12595
		internal const string SampleUrlEventReceiverDefinitionCollection = "{apiroot}/web/eventreceivers";

		// Token: 0x04003134 RID: 12596
		internal const string SampleUrlEventReceiverDefinition = "{apiroot}/web/eventreceivers({eventreceiverid})";

		// Token: 0x04003135 RID: 12597
		internal const string SampleUrlContentTypeCollection = "{apiroot}/web/lists({listid})/contenttypes";

		// Token: 0x04003136 RID: 12598
		internal const string SampleUrlContentType = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})";

		// Token: 0x04003137 RID: 12599
		internal const string SampleUrlFieldLinkCollection = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks";

		// Token: 0x04003138 RID: 12600
		internal const string SampleUrlFieldLink = "{apiroot}/web/lists({listid})/contenttypes({contenttypeid})/fieldlinks({fieldlinkid})";

		// Token: 0x04003139 RID: 12601
		internal const string SampleUrlChangeCollection = "{apiroot}/web/getchanges({changequery})";

		// Token: 0x0400313A RID: 12602
		internal const string SampleUrlSharedWithUserCollectionn = "{apiroot}/web/getchanges({changequery})/SharedWithUsersHint";

		// Token: 0x0400313B RID: 12603
		internal const string SampleUrlFileVersionEventCollection = "{apiroot}/web/lists({listid})/VersionEvents";

		// Token: 0x0400313C RID: 12604
		internal const string SampleUrlBasePermissions = "{apiroot}/web/lists({listid})/effectivebasepermissions";

		// Token: 0x0400313D RID: 12605
		internal const string SampleUrlAttachmentCollection = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles";

		// Token: 0x0400313E RID: 12606
		internal const string SampleUrlAttachment = "{apiroot}/web/lists({listid})/items({itemid})/attachmentfiles({filename})";

		// Token: 0x0400313F RID: 12607
		internal const string SampleUrlAppCollection = "{apiroot}/web/apptiles";

		// Token: 0x04003140 RID: 12608
		internal const string SampleUrlHubSites = "{apiroot}/HubSites";

		// Token: 0x04003141 RID: 12609
		internal const string SampleUrlHubSite = "{apiroot}/HubSites/HubSite({id})";

		// Token: 0x04003142 RID: 12610
		internal const int DefaultCorporateCuratedGalleryAppQueryInterval = 1800;

		// Token: 0x04003143 RID: 12611
		internal const string AudienceUriString = "urn:schemas-microsoft-com:sharepoint:service";

		// Token: 0x04003144 RID: 12612
		internal const string LocalhostString = "localhost";

		// Token: 0x04003145 RID: 12613
		internal const string Send401ForceAuthenticationContextItemKey = "Send401ForceAuthenticationContextItemKey";

		// Token: 0x04003146 RID: 12614
		internal const string NegativeSiteMapContextItemPrefix = "NegativeSiteMap.";

		// Token: 0x04003147 RID: 12615
		internal const string SharePointSystemAccountName = "SHAREPOINT\\system";

		// Token: 0x04003148 RID: 12616
		internal const string SharePointSystemAccountSid = "S-1-0-0";

		// Token: 0x04003149 RID: 12617
		internal const int DefaultDenyPermissionsMaskRefreshInMinutes = 1440;

		// Token: 0x0400314A RID: 12618
		internal const int DefaultSiteSubscriptionCacheRefreshInMinutes = 60;

		// Token: 0x0400314B RID: 12619
		internal const int DefaultPersonalSiteQuotaRefreshInMinutes = 1440;

		// Token: 0x0400314C RID: 12620
		internal const string O365CommunityEndpoint = "http://community.office365.com/{0}/default.aspx";

		// Token: 0x0400314D RID: 12621
		internal const string OfficeSupportUrl = "http://office.microsoft.com/{0}/support";

		// Token: 0x0400314E RID: 12622
		internal const string CommunitySearchEndpoint = "https://communitysearch-public.sharepoint.com";

		// Token: 0x0400314F RID: 12623
		internal const string PunycodePrefix = "xn--";

		// Token: 0x04003150 RID: 12624
		internal const string ServerFilenameRenameToken_Percent = "\u200b％";

		// Token: 0x04003151 RID: 12625
		internal const string ClientFilenameTokenDecoded_Percent = "%";

		// Token: 0x04003152 RID: 12626
		internal const string ClientFilenameTokenEncoded_Percent = "%25";

		// Token: 0x04003153 RID: 12627
		internal const string ServerFilenameRenameToken_Punt = "\u200b＃";

		// Token: 0x04003154 RID: 12628
		internal const string ClientFilenameTokenDecoded_Punt = "#";

		// Token: 0x04003155 RID: 12629
		internal const string ClientFilenameTokenEncoded_Punt = "%23";

		// Token: 0x04003156 RID: 12630
		internal const string ServiceName = "CircuitBreaker";

		// Token: 0x04003157 RID: 12631
		internal const int MaxCBServiceWaitSeconds = 180;

		// Token: 0x04003158 RID: 12632
		internal const string CBServiceKeyPath = "SYSTEM\\CurrentControlSet\\services";

		// Token: 0x04003159 RID: 12633
		internal const string StartState = "Start";

		// Token: 0x0400315A RID: 12634
		internal const uint MaxPageSizeForSiteQuery = 5000U;

		// Token: 0x0400315B RID: 12635
		internal const string AllowListPrefix = "allow:";

		// Token: 0x0400315C RID: 12636
		internal const string DenyListPrefix = "deny:";

		// Token: 0x0400315D RID: 12637
		internal const int MaxDomainCounts = 30;

		// Token: 0x0400315E RID: 12638
		internal const int MaxDomainCountsV2 = 60;

		// Token: 0x0400315F RID: 12639
		internal const int MaxDomainCountsForTenant = 1000;

		// Token: 0x04003160 RID: 12640
		internal const int DefaultFileStoreUploadBufferBlockSize = 12582912;

		// Token: 0x04003161 RID: 12641
		internal const int DefaultFileStoreUploadBufferLength = 10;

		// Token: 0x04003162 RID: 12642
		internal const int DefaultFileStoreMemoryBudgetForTemporaryBufferAllocations = 16777216;

		// Token: 0x04003163 RID: 12643
		internal const int DefaultFileStoreAlwaysInMemoryThresholdForTemporaryBufferAllocations = 1048576;

		// Token: 0x04003164 RID: 12644
		internal const int DefaultFileStoreSizeThresholdForTrackingTemporaryBufferAllocations = 12288;

		// Token: 0x04003165 RID: 12645
		internal const int DefaultFileStoreMaxPerRequestParallelSqlBlobReads = 10;

		// Token: 0x04003166 RID: 12646
		internal const int DefaultFileStoreMaxPerRequestParallelRbsBlobReads = 10;

		// Token: 0x04003167 RID: 12647
		internal const int DefaultFileStoreStreamPrefetchSize = 25165824;

		// Token: 0x04003168 RID: 12648
		internal const int DefaultFileStoreAltStreamPrefetchSize = 16777216;

		// Token: 0x04003169 RID: 12649
		internal const int DefaultFileStoreBlobIndexBranchingFactor = 800;

		// Token: 0x0400316A RID: 12650
		internal const int DefaultFileStoreBlobIndexKeySize = 24;

		// Token: 0x0400316B RID: 12651
		internal const int DefaultFileStoreBlobIndexValueSize = 82;

		// Token: 0x0400316C RID: 12652
		internal const int DefaultFileStoreSqlIndexBlobTargetSize = 65536;

		// Token: 0x0400316D RID: 12653
		internal const int DefaultFileStoreAbsIndexBlobTargetSize = 1048576;

		// Token: 0x0400316E RID: 12654
		internal const int DefaultTransmitBufferSize = 1048576;

		// Token: 0x0400316F RID: 12655
		internal const string PeoplePickerSearchReplicatedMasterSIDPropertyName = "msexchmasteraccountsid";

		// Token: 0x04003170 RID: 12656
		internal const int StreamIdIndexWordSSR = 0;

		// Token: 0x04003171 RID: 12657
		internal const int StreamIdIndexPowerPointSSR = 0;

		// Token: 0x04003172 RID: 12658
		internal const int StreamIdIndexVisioSSR = 0;

		// Token: 0x04003173 RID: 12659
		internal const int StreamIdIndexExcelSSR = 1;

		// Token: 0x04003174 RID: 12660
		internal const string StreamScopeForSSRFetch = "/preview/";

		// Token: 0x04003175 RID: 12661
		internal const string PreFetchAndCacheSSR = "usecachedssr";

		// Token: 0x04003176 RID: 12662
		internal const string PrefetchAndCacheSSRCorrelationId = "prefetchSSRCorrelationId";

		// Token: 0x04003177 RID: 12663
		internal const uint MaxSupportedSSRSizeForCache = 2097152U;

		// Token: 0x04003178 RID: 12664
		internal const long AMSIContentSizeLimitSystemMax = 1073741824L;

		// Token: 0x04003179 RID: 12665
		internal const long AMSIContentSizeLimitDefault = 1073741824L;

		// Token: 0x0400317A RID: 12666
		internal const string WOPIDiagnosticsDataHeader = "X-WOPI-Diagnostics";

		// Token: 0x0400317B RID: 12667
		internal const string WOPIDiagnosticsDataKey = "WOPIDiagnosticsDataKey";

		// Token: 0x0400317C RID: 12668
		internal const string WOPINoEmitNavInfo = "WOPINoEmitNavInfo";

		// Token: 0x0400317D RID: 12669
		internal const string SSRCacheHitStatus = "SSRCacheHitStatus";

		// Token: 0x0400317E RID: 12670
		internal const string SSRFoundInCache = "SSRFoundInCache";

		// Token: 0x0400317F RID: 12671
		internal const string SSRFoundInStoreButNotInCache = "SSRFoundInStoreButNotInCache";

		// Token: 0x04003180 RID: 12672
		internal const string SSRNotFoundInStoreAndCache = "SSRNotFoundInStoreAndCache";

		// Token: 0x04003181 RID: 12673
		internal static readonly string SharePointErrorHeader = "SharePointError";

		// Token: 0x04003182 RID: 12674
		internal static readonly string ConfigDbKeyName = SPUtilityInternal.VKEY_FPSEV3ConfigDb;

		// Token: 0x04003183 RID: 12675
		internal static readonly string SharePointConfigurationKeyName = SPUtilityInternal.VKEY_FPSEVer;

		// Token: 0x04003184 RID: 12676
		internal static readonly string FarmAdminKeyName = SPUtilityInternal.VKEY_FPSEFarmAdmin;

		// Token: 0x04003185 RID: 12677
		internal static readonly string ApplicationCredentialKeyName = SPUtilityInternal.VKEY_FPSEVerSecureGlobal;

		// Token: 0x04003186 RID: 12678
		internal static readonly string AllUnassignedWebSiteHostName = "SharePoint";

		// Token: 0x04003187 RID: 12679
		internal static readonly string AdminObjectName = "WSS_Administration";

		// Token: 0x04003188 RID: 12680
		internal static readonly string DefaultAdminContentDbName = "WSS_AdminContent";

		// Token: 0x04003189 RID: 12681
		internal static readonly string FarmAdministratorsGroupId = "Farm Administrators";

		// Token: 0x0400318A RID: 12682
		internal static readonly string DelegatedAdministratorsGroupId = "Delegated Administrators";

		// Token: 0x0400318B RID: 12683
		internal static readonly string AdminSiteName = "SharePoint Central Administration v4";

		// Token: 0x0400318C RID: 12684
		internal static readonly string AdminSiteNamePreviousVersion = "SharePoint Central Administration v3";

		// Token: 0x0400318D RID: 12685
		internal static readonly string SharePointDefaultWebAppName = "SharePoint - {0}{1}";

		// Token: 0x0400318E RID: 12686
		internal static readonly int MaxFileAccessAttempts = 10;

		// Token: 0x0400318F RID: 12687
		internal static readonly int DefaultMaxAuditLogTrimmingRetention = 30;

		// Token: 0x04003190 RID: 12688
		internal static readonly int MaxAuditLogRetentionInDays = 90;

		// Token: 0x04003191 RID: 12689
		internal static readonly int MaxFileAccessDelay = 1000;

		// Token: 0x04003192 RID: 12690
		internal static readonly string ConfigDbDsn2ValueName = "dsn2";

		// Token: 0x04003193 RID: 12691
		internal static readonly string ConfigDbDsnValueName = "dsn";

		// Token: 0x04003194 RID: 12692
		internal static readonly string ConfigDbIdValueName = "Id";

		// Token: 0x04003195 RID: 12693
		internal static readonly string ConfigCacheReadSLAValueName = "ReadSLA";

		// Token: 0x04003196 RID: 12694
		internal static readonly string ConfigCacheWriteSLAValueName = "WriteSLA";

		// Token: 0x04003197 RID: 12695
		internal static readonly string ServerIdValueName = "ServerId";

		// Token: 0x04003198 RID: 12696
		internal static readonly string AdminServerLocationName = "AdminServerLocation";

		// Token: 0x04003199 RID: 12697
		internal static readonly string VersionName = "Version";

		// Token: 0x0400319A RID: 12698
		internal static readonly string ApplicationCredentialValueName = "AppCredentialKey";

		// Token: 0x0400319B RID: 12699
		internal static readonly string CentralAdministrationURLValueName = "CentralAdministrationURL";

		// Token: 0x0400319C RID: 12700
		internal static readonly string AlwaysRouteToSelf = "AlwaysRouteToSelf";

		// Token: 0x0400319D RID: 12701
		internal static readonly string RouteToSelfIfPossible = "RouteToSelfIfPossible";

		// Token: 0x0400319E RID: 12702
		internal static readonly string RouteToSameRoleIfPossible = "RouteToSameRoleIfPossible";

		// Token: 0x0400319F RID: 12703
		internal static readonly string DatabaseCollation = SqlSession.DefaultCollation;

		// Token: 0x040031A0 RID: 12704
		internal static readonly string ServerCollationPart1 = "SQL_Latin1_General";

		// Token: 0x040031A1 RID: 12705
		internal static readonly string ServerCollationPart2 = "CI_AS";

		// Token: 0x040031A2 RID: 12706
		internal static readonly string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

		// Token: 0x040031A3 RID: 12707
		internal static readonly string AdminWorkerProcessGroupName = "WSS_ADMIN_WPG";

		// Token: 0x040031A4 RID: 12708
		internal static readonly string FarmAdminGroupName = "WSS_RESTRICTED_WPG_V4";

		// Token: 0x040031A5 RID: 12709
		internal static readonly string WorkerProcessGroupName = "WSS_WPG";

		// Token: 0x040031A6 RID: 12710
		internal static readonly string ContentApplicationSqlRole = "WSS_Content_Application_Pools";

		// Token: 0x040031A7 RID: 12711
		internal static readonly string ThreadContextCompatibilityLevel = "SPThreadContext.CompatibilityLevel";

		// Token: 0x040031A8 RID: 12712
		internal static readonly string ThreadContextUserOverrideLanguages = "SPThreadContext.UserOverrideLanguages";

		// Token: 0x040031A9 RID: 12713
		internal static readonly string ThreadContextUserAcceptLanguages = "SPThreadContext.UserAcceptLanguages";

		// Token: 0x040031AA RID: 12714
		internal static readonly string ThreadContextUserPreferredUILanguages = "SPThreadContext.UserPreferredUILanguages";

		// Token: 0x040031AB RID: 12715
		internal static readonly string ShellAccessRole = "SharePoint_Shell_Access";

		// Token: 0x040031AC RID: 12716
		internal static readonly int SiteNameMaxLength = 128;

		// Token: 0x040031AD RID: 12717
		internal static readonly int MaximumSiteLength = SPConstants.SiteNameMaxLength;

		// Token: 0x040031AE RID: 12718
		internal static readonly int SitePathMaxLength = 255;

		// Token: 0x040031AF RID: 12719
		internal static readonly int PersistedObjectNameMaxLength = 128;

		// Token: 0x040031B0 RID: 12720
		internal static readonly int DisplayNameMaxLength = 128;

		// Token: 0x040031B1 RID: 12721
		internal static readonly int ServerAddressMaxLength = 128;

		// Token: 0x040031B2 RID: 12722
		internal static readonly int ServiceInstanceMaxLength = 128;

		// Token: 0x040031B3 RID: 12723
		internal static readonly int ConnectionStringMaxLength = 384;

		// Token: 0x040031B4 RID: 12724
		internal static readonly int MailAddressMaxLength = 128;

		// Token: 0x040031B5 RID: 12725
		internal static readonly int VersionMaxLength = 64;

		// Token: 0x040031B6 RID: 12726
		internal static int MaxDependenciesPerObject = 32;

		// Token: 0x040031B7 RID: 12727
		internal static readonly int InvalidRowVersion = -1;

		// Token: 0x040031B8 RID: 12728
		internal static readonly int ObjectTableColumns = 6;

		// Token: 0x040031B9 RID: 12729
		internal static readonly Version YukonProductVersion = new Version(9, 0, 0, 0);

		// Token: 0x040031BA RID: 12730
		internal static readonly string EmptyGuidArgumentExceptionMessage = "Value cannot be Guid.Empty.";

		// Token: 0x040031BB RID: 12731
		internal static readonly string InvalidObjectIdArgumentExceptionMessage = "Value does not have a valid object identifier. (Guid.Empty)";

		// Token: 0x040031BC RID: 12732
		internal static readonly string ServiceConfigurationInUseExceptionMessage = "This service configuration is in use.  Please remove all participants before attempting to delete this.";

		// Token: 0x040031BD RID: 12733
		internal static readonly string BlobConcurrencyExceptionMessage = "Blob was updated or removed during read.";

		// Token: 0x040031BE RID: 12734
		internal static string DefaultLocalObjectName = "";

		// Token: 0x040031BF RID: 12735
		internal static string SerializedObjectElement = "object";

		// Token: 0x040031C0 RID: 12736
		internal static string SerializedFieldElement = "fld";

		// Token: 0x040031C1 RID: 12737
		internal static string SerializedSystemFieldElement = "sFld";

		// Token: 0x040031C2 RID: 12738
		internal static string SerializedFieldType = "type";

		// Token: 0x040031C3 RID: 12739
		internal static string SerializedFieldName = "name";

		// Token: 0x040031C4 RID: 12740
		internal static string SerializedFieldValue = "value";

		// Token: 0x040031C5 RID: 12741
		internal static string NullTypeValue = "null";

		// Token: 0x040031C6 RID: 12742
		internal static string SerializedFaultyTypeElement = "Faulty";

		// Token: 0x040031C7 RID: 12743
		internal static string IisFilterSchemaClassName = "IIsFilter";

		// Token: 0x040031C8 RID: 12744
		internal static string IisWebSiteSchemaClassName = "IIsWebServer";

		// Token: 0x040031C9 RID: 12745
		internal static string IisVirtualDirectorySchemaClassName = "IIsWebVirtualDir";

		// Token: 0x040031CA RID: 12746
		internal static string IisApplicationPoolSchemaClassName = "IIsApplicationPool";

		// Token: 0x040031CB RID: 12747
		internal static string IisWebFileSchemaClassName = "IIsWebFile";

		// Token: 0x040031CC RID: 12748
		internal static readonly string vtiBuildVersionFormat = "vti_buildversion:SR|{0}";

		// Token: 0x040031CD RID: 12749
		internal static readonly string vtiMetadictFormat = "vti_extenderversion:SR|{0}";

		// Token: 0x040031CE RID: 12750
		internal static readonly string vtiEncoding = "vti_encoding:SR|utf8-nl";

		// Token: 0x040031CF RID: 12751
		internal static string TimerServiceNamePreviousVersion = "SPTimerV3";

		// Token: 0x040031D0 RID: 12752
		internal static string TimerServiceName = "SPTimerV4";

		// Token: 0x040031D1 RID: 12753
		internal static string AdminServiceName = "SPAdminV4";

		// Token: 0x040031D2 RID: 12754
		internal static string VssWriterServiceName = "SPWriterV4";

		// Token: 0x040031D3 RID: 12755
		internal static string TraceServiceName = "SPTraceV4";

		// Token: 0x040031D4 RID: 12756
		internal static string UserCodeServiceName = "SPUserCodeV4";

		// Token: 0x040031D5 RID: 12757
		internal static string CacheServiceName = "AppFabricCachingService";

		// Token: 0x040031D6 RID: 12758
		internal static string CachedProvisioningSPSite = "PROVISIONING_SPSITE";

		// Token: 0x040031D7 RID: 12759
		internal static readonly TimeSpan DefaultAsynchronousJobTimeout = new TimeSpan(0, 12, 0, 0);

		// Token: 0x040031D8 RID: 12760
		internal static string SearchProviderNamePropertyName = "SearchProviderName";

		// Token: 0x040031D9 RID: 12761
		internal static readonly string RequestGuid = "@RequestGuid";

		// Token: 0x040031DA RID: 12762
		internal static readonly string[] OfficeClientUserAgents = new string[] { "Microsoft Data Access Internet Publishing Provider Protocol Discovery", "MSFrontPage", "Test for Web Form Existence", "Microsoft Office" };

		// Token: 0x040031DB RID: 12763
		internal static readonly string EdgeProbesURISuffix = "sharepointonline.com.akadns.net";

		// Token: 0x040031DC RID: 12764
		internal static readonly int MaxFileNameUniquifierPrefixSuffixLength = 10;

		// Token: 0x040031DD RID: 12765
		internal static readonly Guid StreamIdGuidForWordSSR = new Guid("61774fff-6563-6964-7478-6d6c00000000");

		// Token: 0x040031DE RID: 12766
		internal static readonly Guid StreamIdGuidForPowerPointSSR = new Guid("74654fff-7a62-7069-0000-000000000000");

		// Token: 0x040031DF RID: 12767
		internal static readonly Guid StreamIdGuidForVisioSSR = new Guid("70664fff-7064-676e-0000-000000000000");

		// Token: 0x040031E0 RID: 12768
		internal static readonly Guid StreamIdGuidForExcelSSR = new Guid("6e634fff-6a74-6f73-6e00-000000000000");

		// Token: 0x040031E1 RID: 12769
		internal static readonly Dictionary<string, int> SystemPredefinedTargetedEndpoints = new Dictionary<string, int>
		{
			{ "/_vti_bin/WebPartPages.asmx", 1 },
			{ "/_admin/BDC/AddBDCApplication.aspx", 1 },
			{ "/BusinessDataMetadataCatalog/BDCMetadata.bdcm", 1 },
			{ "/_layouts/15/qr.aspx", 1 }
		};

		// Token: 0x040031E2 RID: 12770
		internal static readonly Guid killswitchStatsUpdateForContentDBs = new Guid("456d8cc0-de15-4f2d-9296-39ed22bd2122");

		// Token: 0x040031E3 RID: 12771
		internal static string EndOfSupportNotificationLink = "https://go.microsoft.com/fwlink/?LinkId=2198656";

		// Token: 0x040031E4 RID: 12772
		internal static DateTime EndOfSupportDate = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 7, 14), TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));

		// Token: 0x040031E5 RID: 12773
		internal static DateTime ScsEndOfSupportDate = TimeZoneInfo.ConvertTimeToUtc(new DateTime(2025, 6, 30), TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time"));

		// Token: 0x040031E6 RID: 12774
		internal static readonly HashSet<string> SignoutRefererSystemPredefinedAllowList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"/_layouts/15/SignOut.aspx", "/_layouts/15/1033/initstrings.js", "/_layouts/15/init.js", "/_layouts/15/theming.js", "/ScriptResource.axd", "/_layouts/15/blank.js", "/ScriptResource.axd", "/WebResource.axd", "/_layouts/15/1033/styles/corev15.css", "/_layouts/15/1033/styles/error.css",
			"/_layouts/15/images/favicon.ico", "/_layouts/15/1033/strings.js", "/_layouts/15/core.js"
		};

		// Token: 0x040031E7 RID: 12775
		internal static string ScsEndOfSupportNotificationLink = "https://go.microsoft.com/fwlink/?linkid=2286927";
	}
}
