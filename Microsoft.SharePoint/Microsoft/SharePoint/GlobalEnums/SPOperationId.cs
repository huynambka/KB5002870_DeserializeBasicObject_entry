using System;

namespace Microsoft.SharePoint.GlobalEnums
{
	// Token: 0x02001AC6 RID: 6854
	internal enum SPOperationId
	{
		// Token: 0x0400B01D RID: 45085
		Unknown,
		// Token: 0x0400B01E RID: 45086
		AadGraph_GraphConnectionUtility_CreateGraphConnection,
		// Token: 0x0400B01F RID: 45087
		AadGraph_GraphConnectionUtility_CreateOAuth2PermissionGrant,
		// Token: 0x0400B020 RID: 45088
		AadGraph_GraphConnectionUtility_CreateOAuth2PermissionGrantByName,
		// Token: 0x0400B021 RID: 45089
		AadGraph_GraphConnectionUtility_CreateServicePrincipal,
		// Token: 0x0400B022 RID: 45090
		AadGraph_GraphConnectionUtility_DeleteOAuth2PermissionGrant,
		// Token: 0x0400B023 RID: 45091
		AadGraph_GraphConnectionUtility_GetAdminConsentedOAuth2PermissionGrantByResourceName,
		// Token: 0x0400B024 RID: 45092
		AadGraph_GraphConnectionUtility_GetOAuth2PermissionGrantByObjectId,
		// Token: 0x0400B025 RID: 45093
		AadGraph_GraphConnectionUtility_GetOAuth2PermissionGrants,
		// Token: 0x0400B026 RID: 45094
		AadGraph_GraphConnectionUtility_GetServicePrincipalByDisplayName,
		// Token: 0x0400B027 RID: 45095
		AadGraph_GraphConnectionUtility_GetServicePrincipalsByAppIds,
		// Token: 0x0400B028 RID: 45096
		AadGraph_GraphConnectionUtility_GetServicePrincipalsByObjectIds,
		// Token: 0x0400B029 RID: 45097
		AadGraph_GraphConnectionUtility_UpdateOAuth2PermissionGrant,
		// Token: 0x0400B02A RID: 45098
		AadGraph_GraphConnectionUtility_UpdateServicePrincipal,
		// Token: 0x0400B02B RID: 45099
		AadGraph_SPOWebAppServicePrincipal_Consent,
		// Token: 0x0400B02C RID: 45100
		AadGraph_SPOWebAppServicePrincipal_Create,
		// Token: 0x0400B02D RID: 45101
		AadGraph_SPOWebAppServicePrincipal_EnsureSPOWebAppServicePrincipal,
		// Token: 0x0400B02E RID: 45102
		AadGraph_SPOWebAppServicePrincipal_GetSPOWebAppServicePrincipal,
		// Token: 0x0400B02F RID: 45103
		AadGraph_SPOWebAppServicePrincipal_PermissionGrant_Delete,
		// Token: 0x0400B030 RID: 45104
		AadGraph_SPOWebAppServicePrincipal_PermissionGrantCollection_GetByObjectId,
		// Token: 0x0400B031 RID: 45105
		AadGraph_SPOWebAppServicePrincipal_PermissionRequestCollection_Approve,
		// Token: 0x0400B032 RID: 45106
		AadGraph_SPOWebAppServicePrincipal_PermissionRequestCollection_Deny,
		// Token: 0x0400B033 RID: 45107
		AadGraph_SPOWebAppServicePrincipal_PermissionRequestCollection_GetById,
		// Token: 0x0400B034 RID: 45108
		AadGraph_SPOWebAppServicePrincipal_Update,
		// Token: 0x0400B035 RID: 45109
		AadGraph_SPOWebAppServicePrincipal_WebApiPermissionRequestList_EnsurePermissionRequestsList,
		// Token: 0x0400B036 RID: 45110
		Analytics_VroomAPIs_DefaultItemToItemTask,
		// Token: 0x0400B037 RID: 45111
		Analytics_VroomAPIs_DrivePopularItems,
		// Token: 0x0400B038 RID: 45112
		Analytics_VroomAPIs_DriveSearchByIds,
		// Token: 0x0400B039 RID: 45113
		Analytics_VroomAPIs_SiteSearch,
		// Token: 0x0400B03A RID: 45114
		Analytics_VroomAPIs_ESTSIssueTime,
		// Token: 0x0400B03B RID: 45115
		Analytics_VroomAPIs_FetchGroupMembershipToken,
		// Token: 0x0400B03C RID: 45116
		Analytics_VroomAPIs_FetchRelevantPeople,
		// Token: 0x0400B03D RID: 45117
		Analytics_VroomAPIs_FetchItemsForRelevantPeople,
		// Token: 0x0400B03E RID: 45118
		Analytics_VroomAPIs_RankFetchedItems,
		// Token: 0x0400B03F RID: 45119
		Analytics_VroomAPIs_ItemToItemESTSIssueTime,
		// Token: 0x0400B040 RID: 45120
		Analytics_VroomAPIs_GetAnalyticsByInterval_Site,
		// Token: 0x0400B041 RID: 45121
		Analytics_VroomAPIs_GetAnalyticsByInterval_Drive,
		// Token: 0x0400B042 RID: 45122
		Analytics_VroomAPIs_GetDisplayNamesOfFileViewers,
		// Token: 0x0400B043 RID: 45123
		Analytics_VroomAPIs_GetDriveOwnerEmailWithElevatedFallback,
		// Token: 0x0400B044 RID: 45124
		Analytics_VroomAPIs_GetExchangeCredentials,
		// Token: 0x0400B045 RID: 45125
		Analytics_VroomAPIs_GetRecommendedItemsAsync,
		// Token: 0x0400B046 RID: 45126
		Analytics_VroomAPIs_ParseSinglePopularItemsReturnFromExo,
		// Token: 0x0400B047 RID: 45127
		Analytics_VroomAPIs_ParseAnalyticsReturnFromExo,
		// Token: 0x0400B048 RID: 45128
		Analytics_VroomAPIs_RedirectRequestToExo,
		// Token: 0x0400B049 RID: 45129
		Analytics_VroomAPIs_RetrieveActivityStats_Site,
		// Token: 0x0400B04A RID: 45130
		Analytics_VroomAPIs_RetrieveActivityStats_Drive,
		// Token: 0x0400B04B RID: 45131
		Analytics_VroomAPIs_RetrieveActivityStatsAsync,
		// Token: 0x0400B04C RID: 45132
		Analytics_VroomAPIs_SendHttpRequestToExo,
		// Token: 0x0400B04D RID: 45133
		Analytics_VroomAPIs_SendItemToItemHttpRequestToExo,
		// Token: 0x0400B04E RID: 45134
		Analytics_VroomAPIs_ItemToItemBaseOperations,
		// Token: 0x0400B04F RID: 45135
		Analytics_VroomAPIs_ItemToItemFanout,
		// Token: 0x0400B050 RID: 45136
		Analytics_VroomAPIs_ItemToItemGetItems,
		// Token: 0x0400B051 RID: 45137
		Analytics_VroomAPIs_ItemToItemGetRelevantPeople,
		// Token: 0x0400B052 RID: 45138
		Analytics_VroomAPIs_ItemToItemGetItemViewers,
		// Token: 0x0400B053 RID: 45139
		Analytics_VroomAPIs_ItemToItemGetTrendingPeople,
		// Token: 0x0400B054 RID: 45140
		Analytics_VroomAPIs_ItemToItemGetManagerChain,
		// Token: 0x0400B055 RID: 45141
		Analytics_VroomAPIs_ItemToItemGroupMembershipPost,
		// Token: 0x0400B056 RID: 45142
		Analytics_VroomAPIs_ItemToItem_ItemDeserialization,
		// Token: 0x0400B057 RID: 45143
		Analytics_VroomAPIs_ItemToItemRankPeople,
		// Token: 0x0400B058 RID: 45144
		Authentication_AAD_ACSHybridCall,
		// Token: 0x0400B059 RID: 45145
		Authentication_AAD_ACSMissingUPNCall,
		// Token: 0x0400B05A RID: 45146
		Authentication_AAD_ACSOutgoingCall,
		// Token: 0x0400B05B RID: 45147
		Authentication_AAD_ACSProxy,
		// Token: 0x0400B05C RID: 45148
		Authentication_BEC_BECOutgoingCall,
		// Token: 0x0400B05D RID: 45149
		Authentication_BEC_BECProxy,
		// Token: 0x0400B05E RID: 45150
		Authentication_Cert_Validate,
		// Token: 0x0400B05F RID: 45151
		Authentication_DC_DCOutgoingCall,
		// Token: 0x0400B060 RID: 45152
		Authentication_FD_AsyncGetUserForLogin,
		// Token: 0x0400B061 RID: 45153
		Authentication_FD_AsyncSearchAndResolve,
		// Token: 0x0400B062 RID: 45154
		Authentication_FD_CheckUserLinks,
		// Token: 0x0400B063 RID: 45155
		Authentication_FD_GetUserForLogin,
		// Token: 0x0400B064 RID: 45156
		Authentication_FD_Resolve,
		// Token: 0x0400B065 RID: 45157
		Authentication_FD_Search,
		// Token: 0x0400B066 RID: 45158
		Authentication_Partner_Resolve,
		// Token: 0x0400B067 RID: 45159
		Authentication_SPO_TimerJob,
		// Token: 0x0400B068 RID: 45160
		Authentication_SPODS_SPODSEndpoint,
		// Token: 0x0400B069 RID: 45161
		Authentication_SPODS_SPODSExhaustion,
		// Token: 0x0400B06A RID: 45162
		Authentication_STS_RequestSecurityToken,
		// Token: 0x0400B06B RID: 45163
		Authentication_NetPipe_RequestSecurityToken,
		// Token: 0x0400B06C RID: 45164
		Authentication_OIDC_CheckRequestElements,
		// Token: 0x0400B06D RID: 45165
		Authentication_OIDC_InitializeAuthHelper,
		// Token: 0x0400B06E RID: 45166
		Authentication_OIDC_BuildAuthToken,
		// Token: 0x0400B06F RID: 45167
		Authentication_OIDC_AuthTokenSignIn,
		// Token: 0x0400B070 RID: 45168
		Authentication_OIDC_SignatureValidationWithCert,
		// Token: 0x0400B071 RID: 45169
		Authentication_OIDC_UsernamePasswordValidation,
		// Token: 0x0400B072 RID: 45170
		Authentication_OIDC_GetAuthCookieContext,
		// Token: 0x0400B073 RID: 45171
		Authentication_OIDC_WriteCookie,
		// Token: 0x0400B074 RID: 45172
		CircuitBreaker_Experimentation_NetworkShare,
		// Token: 0x0400B075 RID: 45173
		CircuitBreaker_Experimentation_NetLogOnRunning,
		// Token: 0x0400B076 RID: 45174
		CircuitBreaker_HealthCheck_ADDCHealthProbe,
		// Token: 0x0400B077 RID: 45175
		CircuitBreaker_HealthCheck_CBSyntheticPingProbe,
		// Token: 0x0400B078 RID: 45176
		CircuitBreaker_HealthCheck_CPUUsageProbe,
		// Token: 0x0400B079 RID: 45177
		CircuitBreaker_HealthCheck_DiskUsageProbe,
		// Token: 0x0400B07A RID: 45178
		CircuitBreaker_HealthCheck_GCDurationProbe,
		// Token: 0x0400B07B RID: 45179
		CircuitBreaker_HealthCheck_HealthValidationHomePageProbe,
		// Token: 0x0400B07C RID: 45180
		CircuitBreaker_HealthCheck_HealthValidationProjectServerPageProbe,
		// Token: 0x0400B07D RID: 45181
		CircuitBreaker_HealthCheck_HealthValidationVisioServicesProbe,
		// Token: 0x0400B07E RID: 45182
		CircuitBreaker_HealthCheck_HealthValidationWacHostingProbe,
		// Token: 0x0400B07F RID: 45183
		CircuitBreaker_HealthCheck_IisLogsAverageLatencyProbe,
		// Token: 0x0400B080 RID: 45184
		CircuitBreaker_HealthCheck_IisLogsErrorsByUserPercentageProbe,
		// Token: 0x0400B081 RID: 45185
		CircuitBreaker_HealthCheck_IisLogsErrorsCountProbe,
		// Token: 0x0400B082 RID: 45186
		CircuitBreaker_HealthCheck_IisLogsErrorsPercentageProbe,
		// Token: 0x0400B083 RID: 45187
		CircuitBreaker_HealthCheck_LongRunningRequestProbe,
		// Token: 0x0400B084 RID: 45188
		CircuitBreaker_HealthCheck_LongTimeUnhealthyProbe,
		// Token: 0x0400B085 RID: 45189
		CircuitBreaker_HealthCheck_MemoryUsageProbe,
		// Token: 0x0400B086 RID: 45190
		CircuitBreaker_HealthCheck_NetworkUsageProbe,
		// Token: 0x0400B087 RID: 45191
		CircuitBreaker_HealthCheck_NeighborsSharedFolderHealthCheck,
		// Token: 0x0400B088 RID: 45192
		CircuitBreaker_HealthCheck_NightlyRecycleProbe,
		// Token: 0x0400B089 RID: 45193
		CircuitBreaker_HealthCheck_OfficeDataLoaderHealthCheck,
		// Token: 0x0400B08A RID: 45194
		CircuitBreaker_HealthCheck_OSDiskUsageProbe,
		// Token: 0x0400B08B RID: 45195
		CircuitBreaker_HealthCheck_RunHealthChecks_Default,
		// Token: 0x0400B08C RID: 45196
		CircuitBreaker_HealthCheck_RunHealthChecks_PuttingMachineInRotation,
		// Token: 0x0400B08D RID: 45197
		CircuitBreaker_HealthCheck_RunHealthChecks_RegularInterval,
		// Token: 0x0400B08E RID: 45198
		CircuitBreaker_HealthCheck_RunHealthChecks_RegularIntervalMaintenance,
		// Token: 0x0400B08F RID: 45199
		CircuitBreaker_HealthCheck_RunHealthChecks_TakingMachineOutOfRotation,
		// Token: 0x0400B090 RID: 45200
		CircuitBreaker_HealthCheck_RunHealthChecks_UpdateMachineStatus,
		// Token: 0x0400B091 RID: 45201
		CircuitBreaker_HealthCheck_SearchQueryEndpointPing,
		// Token: 0x0400B092 RID: 45202
		CircuitBreaker_HealthCheck_ServerState,
		// Token: 0x0400B093 RID: 45203
		CircuitBreaker_HealthCheck_SPServerHealthProbe,
		// Token: 0x0400B094 RID: 45204
		CircuitBreaker_HealthCheck_SPPingProbe,
		// Token: 0x0400B095 RID: 45205
		CircuitBreaker_HealthCheck_StsAppPoolProbe,
		// Token: 0x0400B096 RID: 45206
		CircuitBreaker_HealthCheck_UnknownProbe,
		// Token: 0x0400B097 RID: 45207
		CircuitBreaker_HealthCheck_UPADBLatencyHealthProbe,
		// Token: 0x0400B098 RID: 45208
		CircuitBreaker_HealthCheck_UPAFailureCountHealthProbe,
		// Token: 0x0400B099 RID: 45209
		CircuitBreaker_HealthCheck_UPAServiceLatencyHealthProbe,
		// Token: 0x0400B09A RID: 45210
		CircuitBreaker_HomePagePing_SPPingProbeResponseIs519,
		// Token: 0x0400B09B RID: 45211
		CircuitBreaker_HomePagePing_SPPingProbeResponseIs519_UnderMaintenance,
		// Token: 0x0400B09C RID: 45212
		CircuitBreaker_HomePagePing_Unknown,
		// Token: 0x0400B09D RID: 45213
		CircuitBreaker_HomePagePing_ValidateMachineHealthiness,
		// Token: 0x0400B09E RID: 45214
		CircuitBreaker_HomePagePing_ValidateMachineHealthiness_UnderMaintenance,
		// Token: 0x0400B09F RID: 45215
		CircuitBreaker_HomePagePing_WebServiceCall,
		// Token: 0x0400B0A0 RID: 45216
		CircuitBreaker_HomePagePing_WebServiceCall_UnderMaintenance,
		// Token: 0x0400B0A1 RID: 45217
		CircuitBreaker_HomePagePing_ZeroSyntheticPingDetected,
		// Token: 0x0400B0A2 RID: 45218
		CircuitBreaker_HomePagePing_ZeroSyntheticPingDetected_UnderMaintenance,
		// Token: 0x0400B0A3 RID: 45219
		CircuitBreaker_MachineActionManager_ActionBaseDoAction,
		// Token: 0x0400B0A4 RID: 45220
		CircuitBreaker_MachineActionManager_CreateLongRunningInflightRequestAlertExecuteAction,
		// Token: 0x0400B0A5 RID: 45221
		CircuitBreaker_MachineActionManager_CreateSafetyNetAlertExecuteAction,
		// Token: 0x0400B0A6 RID: 45222
		CircuitBreaker_MachineActionManager_CreateUPAFarmWideOutageExecuteAction,
		// Token: 0x0400B0A7 RID: 45223
		CircuitBreaker_MachineActionManager_DoRestartIISAction,
		// Token: 0x0400B0A8 RID: 45224
		CircuitBreaker_MachineActionManager_InvokeIISReset,
		// Token: 0x0400B0A9 RID: 45225
		CircuitBreaker_MachineActionManager_ReplaceVMExecuteAction,
		// Token: 0x0400B0AA RID: 45226
		CircuitBreaker_MachineActionManager_RestartCBExecuteAction,
		// Token: 0x0400B0AB RID: 45227
		CircuitBreaker_MachineActionManager_RestartCBPostAction,
		// Token: 0x0400B0AC RID: 45228
		CircuitBreaker_MachineActionManager_RestartIIS,
		// Token: 0x0400B0AD RID: 45229
		CircuitBreaker_MachineActionManager_RestartIISExecuteAction,
		// Token: 0x0400B0AE RID: 45230
		CircuitBreaker_MachineActionManager_RestartVMExecuteAction,
		// Token: 0x0400B0AF RID: 45231
		CircuitBreaker_MachineActionManager_RestartVMPostAction,
		// Token: 0x0400B0B0 RID: 45232
		CircuitBreaker_MachineHealingManager_Heal,
		// Token: 0x0400B0B1 RID: 45233
		CircuitBreaker_MachineHealingManager_AutoHealIIS,
		// Token: 0x0400B0B2 RID: 45234
		CircuitBreaker_MachineHealingManager_RestartIIS,
		// Token: 0x0400B0B3 RID: 45235
		CircuitBreaker_MachineRotation_Check,
		// Token: 0x0400B0B4 RID: 45236
		CircuitBreaker_MaintenanceModeDetection_Check,
		// Token: 0x0400B0B5 RID: 45237
		CircuitBreaker_RefreshingFarmStatus_Overall,
		// Token: 0x0400B0B6 RID: 45238
		CircuitBreaker_RefreshingFarmStatus_IndividualMachine,
		// Token: 0x0400B0B7 RID: 45239
		CircuitBreaker_ServiceHealth_MainLoop,
		// Token: 0x0400B0B8 RID: 45240
		CircuitBreaker_ServiceHealth_ServiceRecycle,
		// Token: 0x0400B0B9 RID: 45241
		CircuitBreaker_ServiceHealth_ServiceStop,
		// Token: 0x0400B0BA RID: 45242
		CircuitBreaker_ServiceHealth_ServiceStart,
		// Token: 0x0400B0BB RID: 45243
		CircuitBreaker_StatusXML_Read,
		// Token: 0x0400B0BC RID: 45244
		CircuitBreaker_StatusXML_Write,
		// Token: 0x0400B0BD RID: 45245
		CircuitBreaker_WebService_Add,
		// Token: 0x0400B0BE RID: 45246
		CircuitBreaker_WebService_AutoHealIIS,
		// Token: 0x0400B0BF RID: 45247
		CircuitBreaker_WebService_AutoHealIIS_Forced,
		// Token: 0x0400B0C0 RID: 45248
		CircuitBreaker_WebService_IsFarmAvailabilityThresholdMaintained,
		// Token: 0x0400B0C1 RID: 45249
		CircuitBreaker_WebService_IsMachineNormallyHealthy,
		// Token: 0x0400B0C2 RID: 45250
		CircuitBreaker_WebService_MarkMachineRegisteredInNLB,
		// Token: 0x0400B0C3 RID: 45251
		CircuitBreaker_WebService_MaxNumberOfMachinesOutOfRotationSimultaneously,
		// Token: 0x0400B0C4 RID: 45252
		CircuitBreaker_WebService_MaxQuotaForMaintenance,
		// Token: 0x0400B0C5 RID: 45253
		CircuitBreaker_WebService_RestartIIS,
		// Token: 0x0400B0C6 RID: 45254
		CircuitBreaker_WebService_RestartIIS_Forced,
		// Token: 0x0400B0C7 RID: 45255
		CircuitBreaker_WebService_RestartVM,
		// Token: 0x0400B0C8 RID: 45256
		CircuitBreaker_WebService_RestartVM_Forced,
		// Token: 0x0400B0C9 RID: 45257
		CircuitBreaker_WebService_TryGetMachinesStatusInFarm,
		// Token: 0x0400B0CA RID: 45258
		CircuitBreaker_WebService_TryIisReset,
		// Token: 0x0400B0CB RID: 45259
		CircuitBreaker_WebService_TryPutMachineIntoRotation,
		// Token: 0x0400B0CC RID: 45260
		CircuitBreaker_WebService_TryPutMachineIntoRotation_Forced,
		// Token: 0x0400B0CD RID: 45261
		CircuitBreaker_WebService_TryPutMachineIntoRotationWithIdentity,
		// Token: 0x0400B0CE RID: 45262
		CircuitBreaker_WebService_TryPutMachineIntoRotationWithIdentity_Forced,
		// Token: 0x0400B0CF RID: 45263
		CircuitBreaker_WebService_TryStartOfVMReStart,
		// Token: 0x0400B0D0 RID: 45264
		CircuitBreaker_WebService_TryTakeMachineOutOfRotation,
		// Token: 0x0400B0D1 RID: 45265
		CircuitBreaker_WebService_TryTakeMachineOutOfRotation_Forced,
		// Token: 0x0400B0D2 RID: 45266
		CircuitBreaker_WebService_TryTakeMachineOutOfRotationWithIdentity,
		// Token: 0x0400B0D3 RID: 45267
		CircuitBreaker_WebService_TryTakeMachineOutOfRotationWithIdentity_Forced,
		// Token: 0x0400B0D4 RID: 45268
		CircuitBreaker_WebService_ValidateMachineHealthiness,
		// Token: 0x0400B0D5 RID: 45269
		CloudVideo_Migration_SchedulerJobOnProcessSite,
		// Token: 0x0400B0D6 RID: 45270
		Compliance_SubstrateRetention_ExpireData,
		// Token: 0x0400B0D7 RID: 45271
		Compliance_SubstrateRetention_GetAzureConnection,
		// Token: 0x0400B0D8 RID: 45272
		Compliance_SubstrateRetention_GetPolicyRule,
		// Token: 0x0400B0D9 RID: 45273
		CrossFarm_API_AddCrossFarmMessage,
		// Token: 0x0400B0DA RID: 45274
		CrossFarm_Handler_CrossGeoTenantStore,
		// Token: 0x0400B0DB RID: 45275
		CrossFarm_Handler_TrackedItem,
		// Token: 0x0400B0DC RID: 45276
		CrossFarm_Messenger_BroadcastCrossFarmMessage,
		// Token: 0x0400B0DD RID: 45277
		CrossFarm_Messenger_EnqueueCrossFarmMessage,
		// Token: 0x0400B0DE RID: 45278
		CrossFarm_Messenger_SendCrossFarmMessage,
		// Token: 0x0400B0DF RID: 45279
		CrossFarm_TimerJob_Latency,
		// Token: 0x0400B0E0 RID: 45280
		CrossFarm_TimerJob_LatencyCrossGeoTenantStore,
		// Token: 0x0400B0E1 RID: 45281
		CrossFarm_TimerJob_LatencyTrackedItem,
		// Token: 0x0400B0E2 RID: 45282
		CrossFarm_TimerJob_ProcessCrossFarmMessage,
		// Token: 0x0400B0E3 RID: 45283
		CrossFarm_TimerJob_SendCrossFarmMessage,
		// Token: 0x0400B0E4 RID: 45284
		DivestitureMerger_UserMigration_AddPropertiesEntry,
		// Token: 0x0400B0E5 RID: 45285
		DivestitureMerger_UserMigration_EnabledFeature,
		// Token: 0x0400B0E6 RID: 45286
		DivestitureMerger_UserMigration_GetPropertiesByFilter,
		// Token: 0x0400B0E7 RID: 45287
		DivestitureMerger_UserMigration_GetPropertiesEntry,
		// Token: 0x0400B0E8 RID: 45288
		DivestitureMerger_UserMigration_IsFeatureEnabled,
		// Token: 0x0400B0E9 RID: 45289
		DivestitureMerger_UserMigration_RemoveAllPropertiesEntries,
		// Token: 0x0400B0EA RID: 45290
		DivestitureMerger_UserMigration_UpdatePropertiesEntryCore,
		// Token: 0x0400B0EB RID: 45291
		EnsurePictureIsFresh,
		// Token: 0x0400B0EC RID: 45292
		ExchangeUtility,
		// Token: 0x0400B0ED RID: 45293
		FederatedDirectory_Requests_ClientType,
		// Token: 0x0400B0EE RID: 45294
		FederatedDirectory_Operations,
		// Token: 0x0400B0EF RID: 45295
		Flighting_FlightKPIMonitoring_TestOperation,
		// Token: 0x0400B0F0 RID: 45296
		GarbageCollector_GCListener_ClrExecutionEngineSuspension,
		// Token: 0x0400B0F1 RID: 45297
		Groups_Groupify_AddGroupifyMenuButton,
		// Token: 0x0400B0F2 RID: 45298
		Groups_Groupify_ProvisionGroupifyHomepage,
		// Token: 0x0400B0F3 RID: 45299
		Groups_Groupify_GetGroupSiteConversionData,
		// Token: 0x0400B0F4 RID: 45300
		IsPictureCacheRecent,
		// Token: 0x0400B0F5 RID: 45301
		ItemReference_SyncJob_AddWorkItem,
		// Token: 0x0400B0F6 RID: 45302
		ItemReference_SyncJob_AddAutoBackoffWorkItem,
		// Token: 0x0400B0F7 RID: 45303
		ItemReference_SyncJob_RunForOneUser,
		// Token: 0x0400B0F8 RID: 45304
		ItemReference_SyncJob_ProcessAutoBackoffWorkItem,
		// Token: 0x0400B0F9 RID: 45305
		ItemReference_SyncJob_SyncTrackedItemForUser,
		// Token: 0x0400B0FA RID: 45306
		ItemReference_SyncJob_GetTrackedItemUpdatesRestAPI,
		// Token: 0x0400B0FB RID: 45307
		ItemReference_SyncJob_CheckUpdatesInRemoteFarm,
		// Token: 0x0400B0FC RID: 45308
		ItemReference_EntryPoints_SPSharingPermissionsHelper,
		// Token: 0x0400B0FD RID: 45309
		ItemReference_EntryPoints_SPShareHandler,
		// Token: 0x0400B0FE RID: 45310
		ItemReference_EntryPoints_ObjectSharingContext,
		// Token: 0x0400B0FF RID: 45311
		ItemReference_EntryPoints_InvitationManager,
		// Token: 0x0400B100 RID: 45312
		ItemReference_MigrationJob_RunForOneUser,
		// Token: 0x0400B101 RID: 45313
		ItemReference_MigrationJob_StartMigration,
		// Token: 0x0400B102 RID: 45314
		ItemReference_Storage_ReferenceExists,
		// Token: 0x0400B103 RID: 45315
		ItemReference_Storage_ReferenceCreate,
		// Token: 0x0400B104 RID: 45316
		ItemReference_Storage_ReferenceRead,
		// Token: 0x0400B105 RID: 45317
		ItemReference_Storage_ReferenceReadAllItems,
		// Token: 0x0400B106 RID: 45318
		ItemReference_Storage_ReferenceUpdate,
		// Token: 0x0400B107 RID: 45319
		ItemReference_Storage_ReferenceUpsert,
		// Token: 0x0400B108 RID: 45320
		ItemReference_Storage_ReferenceDelete,
		// Token: 0x0400B109 RID: 45321
		ItemReference_Storage_GetSPIRStorageManager,
		// Token: 0x0400B10A RID: 45322
		ItemReference_Storage_GetSPIRStorageManagerUrl,
		// Token: 0x0400B10B RID: 45323
		ItemReference_Storage_GetSPIRStorageManagerWeb,
		// Token: 0x0400B10C RID: 45324
		ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContext,
		// Token: 0x0400B10D RID: 45325
		ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContextArray,
		// Token: 0x0400B10E RID: 45326
		ItemReference_SWMViewWorker_GetSharedWithMeDocs,
		// Token: 0x0400B10F RID: 45327
		ItemReference_SWMViewWorker_GetSharedWithResultsAsListItems,
		// Token: 0x0400B110 RID: 45328
		ItemReference_SWMViewWorker_LogSWMItemsMissingFromItemReferencePostMigration,
		// Token: 0x0400B111 RID: 45329
		Manifests_TimerJob_GetManifests,
		// Token: 0x0400B112 RID: 45330
		Microservice_Deployment,
		// Token: 0x0400B113 RID: 45331
		Microservices_MediaTA_AnalysisRequest,
		// Token: 0x0400B114 RID: 45332
		Microservices_PushNotification_MakeRequestWithRetriesBackground,
		// Token: 0x0400B115 RID: 45333
		MultiGeo_Alert_CheckContentMovedInTargetFarmFailed,
		// Token: 0x0400B116 RID: 45334
		MultiGeo_Alert_ConflictIssue,
		// Token: 0x0400B117 RID: 45335
		MultiGeo_Alert_CrossFarmIncompatible,
		// Token: 0x0400B118 RID: 45336
		MultiGeo_Alert_FastRescueCleanupPhaseMoveJobs,
		// Token: 0x0400B119 RID: 45337
		MultiGeo_Alert_FeatureUpgrading,
		// Token: 0x0400B11A RID: 45338
		MultiGeo_Alert_HeartBeatExpectedError,
		// Token: 0x0400B11B RID: 45339
		MultiGeo_Alert_HeartBeatListSaveConflict,
		// Token: 0x0400B11C RID: 45340
		MultiGeo_Alert_HeartBeatUnexpectedError,
		// Token: 0x0400B11D RID: 45341
		MultiGeo_Alert_InternalServerError,
		// Token: 0x0400B11E RID: 45342
		MultiGeo_Alert_InternalUnexpectedFailure,
		// Token: 0x0400B11F RID: 45343
		MultiGeo_Alert_InvalidTenantState,
		// Token: 0x0400B120 RID: 45344
		MultiGeo_Alert_LongRunningMoveJobs,
		// Token: 0x0400B121 RID: 45345
		MultiGeo_Alert_MaxMoveStepRetryCount,
		// Token: 0x0400B122 RID: 45346
		MultiGeo_Alert_MoveJobConcurrentRun,
		// Token: 0x0400B123 RID: 45347
		MultiGeo_Alert_NonFinalState,
		// Token: 0x0400B124 RID: 45348
		MultiGeo_Alert_PossibleStuckPostSiteMoveWorkItem,
		// Token: 0x0400B125 RID: 45349
		MultiGeo_Alert_PostSiteMoveValidationFailed,
		// Token: 0x0400B126 RID: 45350
		MultiGeo_Alert_PotentialConcurrence,
		// Token: 0x0400B127 RID: 45351
		MultiGeo_Alert_Prerun,
		// Token: 0x0400B128 RID: 45352
		MultiGeo_Alert_SiteSubscription_Mismatch,
		// Token: 0x0400B129 RID: 45353
		MultiGeo_Alert_StuckNotStartedInitMoveJobs,
		// Token: 0x0400B12A RID: 45354
		MultiGeo_Alert_StuckNotSupportedInitMoveJobs,
		// Token: 0x0400B12B RID: 45355
		MultiGeo_Alert_StuckQueuedInitMoveJobs,
		// Token: 0x0400B12C RID: 45356
		MultiGeo_Alert_StuckShouldBeFinishedMoveJobs,
		// Token: 0x0400B12D RID: 45357
		MultiGeo_Alert_StuckShouldRunMoveJobs,
		// Token: 0x0400B12E RID: 45358
		MultiGeo_Alert_TryCheckoutMoveJob,
		// Token: 0x0400B12F RID: 45359
		MultiGeo_Alert_WithoutWorkItem_StuckInProgressWorkingMoveJobs,
		// Token: 0x0400B130 RID: 45360
		MultiGeo_Alert_WithoutWorkItem_StuckStartedWorkingMoveJobs,
		// Token: 0x0400B131 RID: 45361
		MultiGeo_Alert_WithWorkItem_StuckInProgressWorkingMoveJobs,
		// Token: 0x0400B132 RID: 45362
		MultiGeo_Alert_WithWorkItem_StuckStartedWorkingMoveJobs,
		// Token: 0x0400B133 RID: 45363
		MultiGeo_Alert_WorkflowFailed,
		// Token: 0x0400B134 RID: 45364
		MultiGeo_Alert_WorkflowInitilization_Critical,
		// Token: 0x0400B135 RID: 45365
		MultiGeo_Alert_WorkflowInitilization_PersistTaskStateException,
		// Token: 0x0400B136 RID: 45366
		MultiGeo_Alert_WorkflowInitilization_PersistTaskStateFalse,
		// Token: 0x0400B137 RID: 45367
		MultiGeo_Alert_WorkflowInitilization_PersistTaskStateTrue,
		// Token: 0x0400B138 RID: 45368
		MultiGeo_ListOp_AutoIncreaseSiteQuota,
		// Token: 0x0400B139 RID: 45369
		MultiGeo_ListOp_CommitWithRetry,
		// Token: 0x0400B13A RID: 45370
		MultiGeo_ListOp_DeleteListItem,
		// Token: 0x0400B13B RID: 45371
		MultiGeo_ListOp_GetGenericListItems_MoveMetaDataList,
		// Token: 0x0400B13C RID: 45372
		MultiGeo_ListOp_GetGenericListItems_PDLChangedList,
		// Token: 0x0400B13D RID: 45373
		MultiGeo_ListOp_GetGenericListItems_UserMoveCompleteList,
		// Token: 0x0400B13E RID: 45374
		MultiGeo_ListOp_GetGenericListItems_UserMoveWorkList,
		// Token: 0x0400B13F RID: 45375
		MultiGeo_ListOp_UpdateListItem,
		// Token: 0x0400B140 RID: 45376
		MultiGeo_Move_AddMoveJobInTargetFarm,
		// Token: 0x0400B141 RID: 45377
		MultiGeo_Move_AddOrUpdateInitMoveJob,
		// Token: 0x0400B142 RID: 45378
		MultiGeo_Move_AddToPdlChangedList,
		// Token: 0x0400B143 RID: 45379
		MultiGeo_Move_AddToUserMoveCompleteList,
		// Token: 0x0400B144 RID: 45380
		MultiGeo_Move_BackupSiteTaskStep,
		// Token: 0x0400B145 RID: 45381
		MultiGeo_Move_BCSValidation,
		// Token: 0x0400B146 RID: 45382
		MultiGeo_Move_BlockOdbProvisionTaskStep,
		// Token: 0x0400B147 RID: 45383
		MultiGeo_Move_CheckOutTask,
		// Token: 0x0400B148 RID: 45384
		MultiGeo_Move_CleanupGroupMoveTaskStep,
		// Token: 0x0400B149 RID: 45385
		MultiGeo_Move_CleanupTaxonomyGroupTaskStep,
		// Token: 0x0400B14A RID: 45386
		MultiGeo_Move_ClientReadOnlyWindowInSec,
		// Token: 0x0400B14B RID: 45387
		MultiGeo_Move_CommitGroupMoveTaskStep,
		// Token: 0x0400B14C RID: 45388
		MultiGeo_Move_CreateRedirectSiteStep,
		// Token: 0x0400B14D RID: 45389
		MultiGeo_Move_DoesSiteNeedRename,
		// Token: 0x0400B14E RID: 45390
		MultiGeo_Move_DownloadFromABS,
		// Token: 0x0400B14F RID: 45391
		MultiGeo_Move_ExecuteBackupWorkflow,
		// Token: 0x0400B150 RID: 45392
		MultiGeo_Move_ExecuteCleanupWorkflow,
		// Token: 0x0400B151 RID: 45393
		MultiGeo_Move_ExecuteRestoreWorkflow,
		// Token: 0x0400B152 RID: 45394
		MultiGeo_Move_FBIMoveUPAProperties,
		// Token: 0x0400B153 RID: 45395
		MultiGeo_Move_FinishedMove,
		// Token: 0x0400B154 RID: 45396
		MultiGeo_Move_FinishedMove_Test,
		// Token: 0x0400B155 RID: 45397
		MultiGeo_Move_FinishedMoveWithInvalidDuration,
		// Token: 0x0400B156 RID: 45398
		MultiGeo_Move_FinishedMoveWithInvalidDuration_Test,
		// Token: 0x0400B157 RID: 45399
		MultiGeo_Move_GetReserveField,
		// Token: 0x0400B158 RID: 45400
		MultiGeo_Move_InitiateGroupMoveTaskStep,
		// Token: 0x0400B159 RID: 45401
		MultiGeo_Move_MoveUPAPropertiesTaskStep,
		// Token: 0x0400B15A RID: 45402
		MultiGeo_Move_MSODSPublishBackStep,
		// Token: 0x0400B15B RID: 45403
		MultiGeo_Move_NotifySearchFarmTask,
		// Token: 0x0400B15C RID: 45404
		MultiGeo_Move_NotifySourceFarmCleanupTaskStep,
		// Token: 0x0400B15D RID: 45405
		MultiGeo_Move_NotifySourceFarmToUpdateMoveJob,
		// Token: 0x0400B15E RID: 45406
		MultiGeo_Move_NotifyTargetFarmRestoreTaskStep,
		// Token: 0x0400B15F RID: 45407
		MultiGeo_Move_NotifyTargetFarmToAddMoveJob,
		// Token: 0x0400B160 RID: 45408
		MultiGeo_Move_PersistFlowIdsTaskStep,
		// Token: 0x0400B161 RID: 45409
		MultiGeo_Move_PersistOdbInfoTask,
		// Token: 0x0400B162 RID: 45410
		MultiGeo_Move_PersistSiteInfoTaskStep,
		// Token: 0x0400B163 RID: 45411
		MultiGeo_Move_PersistTaxonomyGroupInfoTaskStep,
		// Token: 0x0400B164 RID: 45412
		MultiGeo_Move_PostBackupTaskStep,
		// Token: 0x0400B165 RID: 45413
		MultiGeo_Move_PreValidationTaskStep,
		// Token: 0x0400B166 RID: 45414
		MultiGeo_Move_PublishBackUserServiceInfoStep,
		// Token: 0x0400B167 RID: 45415
		MultiGeo_Move_PutUserMoveJobToSourceFarm,
		// Token: 0x0400B168 RID: 45416
		MultiGeo_Move_PutUserMoveJobToTargetFarm,
		// Token: 0x0400B169 RID: 45417
		MultiGeo_Move_ReconnectUserProfileToMySite,
		// Token: 0x0400B16A RID: 45418
		MultiGeo_Move_ReentrantCheckOutTask,
		// Token: 0x0400B16B RID: 45419
		MultiGeo_Move_RemoveOdbSite,
		// Token: 0x0400B16C RID: 45420
		MultiGeo_Move_ReplicateTaxonomySiteCollectionGroupLatency,
		// Token: 0x0400B16D RID: 45421
		MultiGeo_Move_ReplicateTaxonomySiteCollectionGroupStep,
		// Token: 0x0400B16E RID: 45422
		MultiGeo_Move_Rescheduled,
		// Token: 0x0400B16F RID: 45423
		MultiGeo_Move_RestoreSiteTaskStep,
		// Token: 0x0400B170 RID: 45424
		MultiGeo_Move_RollbackBackupSiteTaskStep,
		// Token: 0x0400B171 RID: 45425
		MultiGeo_Move_RollbackBlockOdbProvisionTaskStep,
		// Token: 0x0400B172 RID: 45426
		MultiGeo_Move_RollbackGroupMoveTaskStep,
		// Token: 0x0400B173 RID: 45427
		MultiGeo_Move_RollbackReplicateTaxonomyGroupStep,
		// Token: 0x0400B174 RID: 45428
		MultiGeo_Move_RollbackRestoredSiteTaskStep,
		// Token: 0x0400B175 RID: 45429
		MultiGeo_Move_SendCleanupSiteFromClient,
		// Token: 0x0400B176 RID: 45430
		MultiGeo_Move_SendMergeCompleteFromClient,
		// Token: 0x0400B177 RID: 45431
		MultiGeo_Move_SendRestoreSiteFromClient,
		// Token: 0x0400B178 RID: 45432
		MultiGeo_Move_ServerReadOnlyWindowInSec,
		// Token: 0x0400B179 RID: 45433
		MultiGeo_Move_SetAbsCredentialsTaskStep,
		// Token: 0x0400B17A RID: 45434
		MultiGeo_Move_SetRestoredSiteToInitialStateTaskStep,
		// Token: 0x0400B17B RID: 45435
		MultiGeo_Move_StartLightWeightMove,
		// Token: 0x0400B17C RID: 45436
		MultiGeo_Move_SwitchUPAToNewTenantInstance,
		// Token: 0x0400B17D RID: 45437
		MultiGeo_Move_SwitchUPAToNewTenantInstanceTaskStep,
		// Token: 0x0400B17E RID: 45438
		MultiGeo_Move_TryStopOdbMove,
		// Token: 0x0400B17F RID: 45439
		MultiGeo_Move_UpdateFlowsTaskStep,
		// Token: 0x0400B180 RID: 45440
		MultiGeo_Move_UpdateMoveJobToCleanupPhase,
		// Token: 0x0400B181 RID: 45441
		MultiGeo_Move_UpdateMoveJobToFinalPhaseInTargetFarm,
		// Token: 0x0400B182 RID: 45442
		MultiGeo_Move_UpdateMRULinksHitRate,
		// Token: 0x0400B183 RID: 45443
		MultiGeo_Move_UpdateMRULinksStep,
		// Token: 0x0400B184 RID: 45444
		MultiGeo_Move_UpdateMRULinksSuccessRate,
		// Token: 0x0400B185 RID: 45445
		MultiGeo_Move_UpdateSiteInfoTaskStep,
		// Token: 0x0400B186 RID: 45446
		MultiGeo_Move_UpdateTaskState,
		// Token: 0x0400B187 RID: 45447
		MultiGeo_Move_UpdateUserInfoTaskStep,
		// Token: 0x0400B188 RID: 45448
		MultiGeo_Move_UploadFileToABS,
		// Token: 0x0400B189 RID: 45449
		MultiGeo_Provision_AddAdlComplete,
		// Token: 0x0400B18A RID: 45450
		MultiGeo_Provision_AddAdlInProgress,
		// Token: 0x0400B18B RID: 45451
		MultiGeo_Provision_CleanupServiceInfo,
		// Token: 0x0400B18C RID: 45452
		MultiGeo_Provision_RemoveAdlComplete,
		// Token: 0x0400B18D RID: 45453
		MultiGeo_Provision_RemoveAdlInProgress,
		// Token: 0x0400B18E RID: 45454
		MultiGeo_RestAPI_CallMsGraphApi,
		// Token: 0x0400B18F RID: 45455
		MultiGeo_RestAPI_CancelUserMoveJobService,
		// Token: 0x0400B190 RID: 45456
		MultiGeo_RestAPI_CreateCrossFarmGroupMoveJobService,
		// Token: 0x0400B191 RID: 45457
		MultiGeo_RestAPI_CreateCrossFarmMoveJob,
		// Token: 0x0400B192 RID: 45458
		MultiGeo_RestAPI_CreateCrossFarmSiteMoveJobService,
		// Token: 0x0400B193 RID: 45459
		MultiGeo_RestAPI_CreateCrossFarmUserMoveJobService,
		// Token: 0x0400B194 RID: 45460
		MultiGeo_RestAPI_CreateGeoAdministratorService,
		// Token: 0x0400B195 RID: 45461
		MultiGeo_RestAPI_CreateGroupMoveJobService,
		// Token: 0x0400B196 RID: 45462
		MultiGeo_RestAPI_CreateSiteMoveJobService,
		// Token: 0x0400B197 RID: 45463
		MultiGeo_RestAPI_CreateUserMoveJob,
		// Token: 0x0400B198 RID: 45464
		MultiGeo_RestAPI_CreateUserMoveJobService,
		// Token: 0x0400B199 RID: 45465
		MultiGeo_RestAPI_DeleteCrossGeoTenantPropertyService,
		// Token: 0x0400B19A RID: 45466
		MultiGeo_RestAPI_DeleteGeoAdministrator,
		// Token: 0x0400B19B RID: 45467
		MultiGeo_RestAPI_DeleteUserMoveJob,
		// Token: 0x0400B19C RID: 45468
		MultiGeo_RestAPI_DeleteUserMoveJobService,
		// Token: 0x0400B19D RID: 45469
		MultiGeo_RestAPI_GetAllLocationsStorageQuotaService,
		// Token: 0x0400B19E RID: 45470
		MultiGeo_RestAPI_GetAllowedDataLocationByLocation,
		// Token: 0x0400B19F RID: 45471
		MultiGeo_RestAPI_GetAllowedDataLocations,
		// Token: 0x0400B1A0 RID: 45472
		MultiGeo_RestAPI_GetChangedCrossGeoTenantPropertyCollection,
		// Token: 0x0400B1A1 RID: 45473
		MultiGeo_RestAPI_GetContentDbSchemaVersion,
		// Token: 0x0400B1A2 RID: 45474
		MultiGeo_RestAPI_GetCrossFarmGroupMoveJobByMoveId,
		// Token: 0x0400B1A3 RID: 45475
		MultiGeo_RestAPI_GetCrossFarmSiteMoveJobByMoveId,
		// Token: 0x0400B1A4 RID: 45476
		MultiGeo_RestAPI_GetCrossFarmUserMoveJobByMoveId,
		// Token: 0x0400B1A5 RID: 45477
		MultiGeo_RestAPI_GetCrossGeoTenantCompatibility,
		// Token: 0x0400B1A6 RID: 45478
		MultiGeo_RestAPI_GetCrossTenantPropertyByPropertyNameAndGeoLocation,
		// Token: 0x0400B1A7 RID: 45479
		MultiGeo_RestAPI_GetDBSchemaCompatibilityCheck,
		// Token: 0x0400B1A8 RID: 45480
		MultiGeo_RestAPI_GetDBSchemaCompatibilityCheckService_EnsureInitialize,
		// Token: 0x0400B1A9 RID: 45481
		MultiGeo_RestAPI_GetGeoAdministrator,
		// Token: 0x0400B1AA RID: 45482
		MultiGeo_RestAPI_GetGeoMoveCompatibilityCheck,
		// Token: 0x0400B1AB RID: 45483
		MultiGeo_RestAPI_GetGeoMoveCompatibilityCheck_Initialize,
		// Token: 0x0400B1AC RID: 45484
		MultiGeo_RestAPI_GetGeoTenantInstanceInfoByGeoLocation,
		// Token: 0x0400B1AD RID: 45485
		MultiGeo_RestAPI_GetGroupMoveJobByGroupName,
		// Token: 0x0400B1AE RID: 45486
		MultiGeo_RestAPI_GetMoveReport,
		// Token: 0x0400B1AF RID: 45487
		MultiGeo_RestAPI_GetMultiGeoTenantModeService,
		// Token: 0x0400B1B0 RID: 45488
		MultiGeo_RestAPI_GetSiteMoveJobByUrl,
		// Token: 0x0400B1B1 RID: 45489
		MultiGeo_RestAPI_GetStorageQuotaByLocationService,
		// Token: 0x0400B1B2 RID: 45490
		MultiGeo_RestAPI_GetTaxonomyReplicationParameters,
		// Token: 0x0400B1B3 RID: 45491
		MultiGeo_RestAPI_GetTaxonomyReplicationParametersService,
		// Token: 0x0400B1B4 RID: 45492
		MultiGeo_RestAPI_GetUnifiedGroup,
		// Token: 0x0400B1B5 RID: 45493
		MultiGeo_RestAPI_GetUserMoveJobById,
		// Token: 0x0400B1B6 RID: 45494
		MultiGeo_RestAPI_GetUserMoveJobByMoveId,
		// Token: 0x0400B1B7 RID: 45495
		MultiGeo_RestAPI_GetUserMoveJobByUpn,
		// Token: 0x0400B1B8 RID: 45496
		MultiGeo_RestAPI_GetUserMoveJobByValidPdl,
		// Token: 0x0400B1B9 RID: 45497
		MultiGeo_RestAPI_GetUserMoveJobsByDirection,
		// Token: 0x0400B1BA RID: 45498
		MultiGeo_RestAPI_GetUserPersonalSiteId,
		// Token: 0x0400B1BB RID: 45499
		MultiGeo_RestAPI_GetUserPersonalSiteIdService_EnsureInitialize,
		// Token: 0x0400B1BC RID: 45500
		MultiGeo_RestAPI_GetUserPersonalSiteLocation,
		// Token: 0x0400B1BD RID: 45501
		MultiGeo_RestAPI_GetUserPersonalSiteLocationService_EnsureInitialize,
		// Token: 0x0400B1BE RID: 45502
		MultiGeo_RestAPI_InitializeStorageQuotasService,
		// Token: 0x0400B1BF RID: 45503
		MultiGeo_RestAPI_MsGraphCallMsGraphApi,
		// Token: 0x0400B1C0 RID: 45504
		MultiGeo_RestAPI_NetworkLatency,
		// Token: 0x0400B1C1 RID: 45505
		MultiGeo_RestAPI_SetGroupPDL,
		// Token: 0x0400B1C2 RID: 45506
		MultiGeo_RestAPI_UpdateCrossFarmGroupMoveJobService,
		// Token: 0x0400B1C3 RID: 45507
		MultiGeo_RestAPI_UpdateCrossFarmSiteMoveJobService,
		// Token: 0x0400B1C4 RID: 45508
		MultiGeo_RestAPI_UpdateCrossFarmUserMoveJobService,
		// Token: 0x0400B1C5 RID: 45509
		MultiGeo_RestAPI_UpdateCrossGeoTenantPropertyService,
		// Token: 0x0400B1C6 RID: 45510
		MultiGeo_RestAPI_UpdateMultiGeoTenantModeService,
		// Token: 0x0400B1C7 RID: 45511
		MultiGeo_RestAPI_UpdateStorageQuotaService,
		// Token: 0x0400B1C8 RID: 45512
		MultiGeo_RestAPI_UpdateTaxonomyReplicationParameters,
		// Token: 0x0400B1C9 RID: 45513
		MultiGeo_RestAPI_UpdateTaxonomyReplicationParametersService,
		// Token: 0x0400B1CA RID: 45514
		MultiGeo_RestAPI_UpdateUserMoveJob,
		// Token: 0x0400B1CB RID: 45515
		MultiGeo_RestAPI_UpdateUserMoveJobService,
		// Token: 0x0400B1CC RID: 45516
		MultiGeo_Scheduler_ActiveOdbMoveSchedulerFeature,
		// Token: 0x0400B1CD RID: 45517
		MultiGeo_Scheduler_AddMoveJobToBackupPhase,
		// Token: 0x0400B1CE RID: 45518
		MultiGeo_Scheduler_AllowedDataLocationCurrentInstanceNotCorrect,
		// Token: 0x0400B1CF RID: 45519
		MultiGeo_Scheduler_AverageTimeOfWorkItems,
		// Token: 0x0400B1D0 RID: 45520
		MultiGeo_Scheduler_BlockedSchedulerConcurrence,
		// Token: 0x0400B1D1 RID: 45521
		MultiGeo_Scheduler_CheckMoveWorkItems,
		// Token: 0x0400B1D2 RID: 45522
		MultiGeo_Scheduler_DirectPublishBackInSec,
		// Token: 0x0400B1D3 RID: 45523
		MultiGeo_Scheduler_EnsureOdbMoveSchedulerFeatureUpToDate,
		// Token: 0x0400B1D4 RID: 45524
		MultiGeo_Scheduler_ExecutePostSiteMoveWorkflow,
		// Token: 0x0400B1D5 RID: 45525
		MultiGeo_Scheduler_HeartBeatExit,
		// Token: 0x0400B1D6 RID: 45526
		MultiGeo_Scheduler_IsValidAutomaticMoveJob,
		// Token: 0x0400B1D7 RID: 45527
		MultiGeo_Scheduler_IsValidDualSyncDTenancy,
		// Token: 0x0400B1D8 RID: 45528
		MultiGeo_Scheduler_IsValidInitMoveJob,
		// Token: 0x0400B1D9 RID: 45529
		MultiGeo_Scheduler_MaxStuckTimeOfWorkItem,
		// Token: 0x0400B1DA RID: 45530
		MultiGeo_Scheduler_MoveCompletedAutomaticMoveJobToCompleteList,
		// Token: 0x0400B1DB RID: 45531
		MultiGeo_Scheduler_MoveFinishedMoveJobToCompleteList,
		// Token: 0x0400B1DC RID: 45532
		MultiGeo_Scheduler_NumberOfWorkitem,
		// Token: 0x0400B1DD RID: 45533
		MultiGeo_Scheduler_OdbCreatedAfterChangePdlBeforeDirectPublishBack,
		// Token: 0x0400B1DE RID: 45534
		MultiGeo_Scheduler_OdbMoveSchedulerJobInterval,
		// Token: 0x0400B1DF RID: 45535
		MultiGeo_Scheduler_PostCleanupFinishedMoveJob,
		// Token: 0x0400B1E0 RID: 45536
		MultiGeo_Scheduler_PostCleanupStuckInitMoveJob,
		// Token: 0x0400B1E1 RID: 45537
		MultiGeo_Scheduler_PostCleanupStuckWorkingMoveJob,
		// Token: 0x0400B1E2 RID: 45538
		MultiGeo_Scheduler_ProcessAutomaticUserMoveJob,
		// Token: 0x0400B1E3 RID: 45539
		MultiGeo_Scheduler_ProcessPendingUserMoveJob,
		// Token: 0x0400B1E4 RID: 45540
		MultiGeo_Scheduler_ProcessRescheduledMoveJob,
		// Token: 0x0400B1E5 RID: 45541
		MultiGeo_Scheduler_ProcessShouldBeFinishedUserMoveJob,
		// Token: 0x0400B1E6 RID: 45542
		MultiGeo_Scheduler_RescheduleFailedMoveJob,
		// Token: 0x0400B1E7 RID: 45543
		MultiGeo_Scheduler_RunAutomaticUserMoveJob,
		// Token: 0x0400B1E8 RID: 45544
		MultiGeo_Scheduler_RunMoveJobScheduler,
		// Token: 0x0400B1E9 RID: 45545
		MultiGeo_Scheduler_SafeToRunAutomaticUserMoveJob,
		// Token: 0x0400B1EA RID: 45546
		MultiGeo_Scheduler_ScanPdlChangedList,
		// Token: 0x0400B1EB RID: 45547
		MultiGeo_Scheduler_ScheduleMoveJobToWorkflow,
		// Token: 0x0400B1EC RID: 45548
		MultiGeo_Scheduler_SchedulePostSiteMoveJobToWorkflow,
		// Token: 0x0400B1ED RID: 45549
		MultiGeo_Scheduler_SchedulerHeartBeat,
		// Token: 0x0400B1EE RID: 45550
		MultiGeo_Scheduler_SchedulerIntervalInSec,
		// Token: 0x0400B1EF RID: 45551
		MultiGeo_Scheduler_SchedulerUpdateHeartBeat,
		// Token: 0x0400B1F0 RID: 45552
		MultiGeo_Scheduler_StartUpInfo,
		// Token: 0x0400B1F1 RID: 45553
		MultiGeo_Scheduler_UpdateBYOKEnabledState,
		// Token: 0x0400B1F2 RID: 45554
		MultiGeo_Scheduler_UpdateCrossGeoCompatibilitiesFailed,
		// Token: 0x0400B1F3 RID: 45555
		MultiGeo_Scheduler_UpdateMoveJobToFinalPhaseInSourceFarm,
		// Token: 0x0400B1F4 RID: 45556
		MultiGeo_StorageQuota_CheckCorrectness,
		// Token: 0x0400B1F5 RID: 45557
		MultiGeo_Taxonomy_ContentTypeReplication,
		// Token: 0x0400B1F6 RID: 45558
		MultiGeo_Taxonomy_TaxonomyReplication,
		// Token: 0x0400B1F7 RID: 45559
		MultiGeo_TenantStore_AddOrUpdateProperty,
		// Token: 0x0400B1F8 RID: 45560
		MultiGeo_TenantStore_AllowedDataLocationDualRead,
		// Token: 0x0400B1F9 RID: 45561
		MultiGeo_TenantStore_Replication,
		// Token: 0x0400B1FA RID: 45562
		MultiGeo_TenantStore_SaveConflict,
		// Token: 0x0400B1FB RID: 45563
		OAuth_Incoming_IdentityTypeAndClient,
		// Token: 0x0400B1FC RID: 45564
		ProcessPictureRequest,
		// Token: 0x0400B1FD RID: 45565
		Project_EUPL_Admin_AddModifyUser,
		// Token: 0x0400B1FE RID: 45566
		Project_EUPL_Admin_AddModifyUser_TotalNetworkLatency,
		// Token: 0x0400B1FF RID: 45567
		Project_EUPL_Admin_EditCustomField,
		// Token: 0x0400B200 RID: 45568
		Project_EUPL_Admin_EditCustomField_TotalNetworkLatency,
		// Token: 0x0400B201 RID: 45569
		Project_EUPL_Admin_EnterpriseProjectTypeDetails,
		// Token: 0x0400B202 RID: 45570
		Project_EUPL_Admin_EnterpriseProjectTypeDetails_TotalNetworkLatency,
		// Token: 0x0400B203 RID: 45571
		Project_EUPL_Admin_EnterpriseProjectTypes,
		// Token: 0x0400B204 RID: 45572
		Project_EUPL_Admin_EnterpriseProjectTypes_TotalNetworkLatency,
		// Token: 0x0400B205 RID: 45573
		Project_EUPL_Admin_WorkflowStages,
		// Token: 0x0400B206 RID: 45574
		Project_EUPL_Admin_WorkflowStages_TotalNetworkLatency,
		// Token: 0x0400B207 RID: 45575
		Project_EUPL_Approvals,
		// Token: 0x0400B208 RID: 45576
		Project_EUPL_Approvals_TotalNetworkLatency,
		// Token: 0x0400B209 RID: 45577
		Project_EUPL_CustomPDP,
		// Token: 0x0400B20A RID: 45578
		Project_EUPL_CustomPDP_TotalNetworkLatency,
		// Token: 0x0400B20B RID: 45579
		Project_EUPL_MyTasks,
		// Token: 0x0400B20C RID: 45580
		Project_EUPL_MyTasks_TotalNetworkLatency,
		// Token: 0x0400B20D RID: 45581
		Project_EUPL_PortfolioStrategy_Prioritizations,
		// Token: 0x0400B20E RID: 45582
		Project_EUPL_PortfolioStrategy_Prioritizations_TotalNetworkLatency,
		// Token: 0x0400B20F RID: 45583
		Project_EUPL_PortfolioStrategy_ProjectStrategicImpact,
		// Token: 0x0400B210 RID: 45584
		Project_EUPL_PortfolioStrategy_ProjectStrategicImpact_TotalNetworkLatency,
		// Token: 0x0400B211 RID: 45585
		Project_EUPL_ProjectCenter,
		// Token: 0x0400B212 RID: 45586
		Project_EUPL_ProjectCenter_TotalNetworkLatency,
		// Token: 0x0400B213 RID: 45587
		Project_EUPL_ProjectDetails,
		// Token: 0x0400B214 RID: 45588
		Project_EUPL_ProjectDetails_TotalNetworkLatency,
		// Token: 0x0400B215 RID: 45589
		Project_EUPL_ProjectInformation,
		// Token: 0x0400B216 RID: 45590
		Project_EUPL_ProjectInformation_TotalNetworkLatency,
		// Token: 0x0400B217 RID: 45591
		Project_EUPL_Project_NewProjectDialog,
		// Token: 0x0400B218 RID: 45592
		Project_EUPL_Project_NewProjectDialog_TotalNetworkLatency,
		// Token: 0x0400B219 RID: 45593
		Project_EUPL_PWAHomePage,
		// Token: 0x0400B21A RID: 45594
		Project_EUPL_PWAHomePage_TotalNetworkLatency,
		// Token: 0x0400B21B RID: 45595
		Project_EUPL_ResourceAssignments,
		// Token: 0x0400B21C RID: 45596
		Project_EUPL_ResourceAssignments_TotalNetworkLatency,
		// Token: 0x0400B21D RID: 45597
		Project_EUPL_ResourceCenter,
		// Token: 0x0400B21E RID: 45598
		Project_EUPL_ResourceCenter_TotalNetworkLatency,
		// Token: 0x0400B21F RID: 45599
		Project_EUPL_ResourceRequests,
		// Token: 0x0400B220 RID: 45600
		Project_EUPL_ResourceRequests_TotalNetworkLatency,
		// Token: 0x0400B221 RID: 45601
		Project_EUPL_ReviewTSDetail,
		// Token: 0x0400B222 RID: 45602
		Project_EUPL_ReviewTSDetail_TotalNetworkLatency,
		// Token: 0x0400B223 RID: 45603
		Project_EUPL_RM_BuildTeam,
		// Token: 0x0400B224 RID: 45604
		Project_EUPL_RM_BuildTeam_TotalNetworkLatency,
		// Token: 0x0400B225 RID: 45605
		Project_EUPL_RM_CapacityPlanning,
		// Token: 0x0400B226 RID: 45606
		Project_EUPL_RM_CapacityPlanning_TotalNetworkLatency,
		// Token: 0x0400B227 RID: 45607
		Project_EUPL_RM_ResAvailability,
		// Token: 0x0400B228 RID: 45608
		Project_EUPL_RM_ResAvailability_TotalNetworkLatency,
		// Token: 0x0400B229 RID: 45609
		Project_EUPL_ScheduleWebPart,
		// Token: 0x0400B22A RID: 45610
		Project_EUPL_ScheduleWebPart_TotalNetworkLatency,
		// Token: 0x0400B22B RID: 45611
		Project_EUPL_Statusing_StatusApprovalsHistory,
		// Token: 0x0400B22C RID: 45612
		Project_EUPL_Statusing_StatusApprovalsHistory_TotalNetworkLatency,
		// Token: 0x0400B22D RID: 45613
		Project_EUPL_TaskDetails,
		// Token: 0x0400B22E RID: 45614
		Project_EUPL_TaskDetails_TotalNetworkLatency,
		// Token: 0x0400B22F RID: 45615
		Project_EUPL_Timesheet_MyTSSummary,
		// Token: 0x0400B230 RID: 45616
		Project_EUPL_Timesheet_MyTSSummary_TotalNetworkLatency,
		// Token: 0x0400B231 RID: 45617
		Project_EUPL_Timesheet_SelectTaskDlg,
		// Token: 0x0400B232 RID: 45618
		Project_EUPL_Timesheet_SelectTaskDlg_TotalNetworkLatency,
		// Token: 0x0400B233 RID: 45619
		Project_EUPL_Timesheet_TimesheetHistory,
		// Token: 0x0400B234 RID: 45620
		Project_EUPL_Timesheet_TimesheetHistory_TotalNetworkLatency,
		// Token: 0x0400B235 RID: 45621
		Project_EUPL_Timesheets,
		// Token: 0x0400B236 RID: 45622
		Project_EUPL_Timesheets_TotalNetworkLatency,
		// Token: 0x0400B237 RID: 45623
		Project_EUPL_UserDelegation_ManageDelegations,
		// Token: 0x0400B238 RID: 45624
		Project_EUPL_UserDelegation_ManageDelegations_TotalNetworkLatency,
		// Token: 0x0400B239 RID: 45625
		Project_EUPL_Views_ProjectPermissions,
		// Token: 0x0400B23A RID: 45626
		Project_EUPL_Views_ProjectPermissions_TotalNetworkLatency,
		// Token: 0x0400B23B RID: 45627
		Project_EUPL_WorkflowStageStatus,
		// Token: 0x0400B23C RID: 45628
		Project_EUPL_WorkflowStageStatus_TotalNetworkLatency,
		// Token: 0x0400B23D RID: 45629
		Project_FilterDal_CalendarTableDataSetCalendars,
		// Token: 0x0400B23E RID: 45630
		Project_FilterDal_CalendarTableDataSetCalendars_Security,
		// Token: 0x0400B23F RID: 45631
		Project_FilterDal_CustomFieldDataSetCustomFields,
		// Token: 0x0400B240 RID: 45632
		Project_FilterDal_CustomFieldDataSetCustomFields_Security,
		// Token: 0x0400B241 RID: 45633
		Project_FilterDal_EngagementDataSetEngagements,
		// Token: 0x0400B242 RID: 45634
		Project_FilterDal_EngagementDataSetEngagements_Security,
		// Token: 0x0400B243 RID: 45635
		Project_FilterDal_LookupTableDataSetLookupTables,
		// Token: 0x0400B244 RID: 45636
		Project_FilterDal_LookupTableDataSetLookupTables_Security,
		// Token: 0x0400B245 RID: 45637
		Project_FilterDal_MyWorkDataSetAssignment,
		// Token: 0x0400B246 RID: 45638
		Project_FilterDal_MyWorkDataSetAssignment_Security,
		// Token: 0x0400B247 RID: 45639
		Project_FilterDal_OptimizerDependencyDataSetOptimizerDependencies,
		// Token: 0x0400B248 RID: 45640
		Project_FilterDal_OptimizerDependencyDataSetOptimizerDependencies_Security,
		// Token: 0x0400B249 RID: 45641
		Project_FilterDal_ProjectCenterDataSetProjectSummaries,
		// Token: 0x0400B24A RID: 45642
		Project_FilterDal_ProjectCenterDataSetProjectSummaries_Security,
		// Token: 0x0400B24B RID: 45643
		Project_FilterDal_ProjectDataSetAssignment,
		// Token: 0x0400B24C RID: 45644
		Project_FilterDal_ProjectDataSetAssignment_Security,
		// Token: 0x0400B24D RID: 45645
		Project_FilterDal_ProjectDataSetProject,
		// Token: 0x0400B24E RID: 45646
		Project_FilterDal_ProjectDataSetProject_Security,
		// Token: 0x0400B24F RID: 45647
		Project_FilterDal_ProjectDataSetProjectResource,
		// Token: 0x0400B250 RID: 45648
		Project_FilterDal_ProjectDataSetProjectResource_Security,
		// Token: 0x0400B251 RID: 45649
		Project_FilterDal_ProjectDataSetTask,
		// Token: 0x0400B252 RID: 45650
		Project_FilterDal_ProjectDataSetTask_Security,
		// Token: 0x0400B253 RID: 45651
		Project_FilterDal_ResourceAssignmentDataSetResourceAssignment,
		// Token: 0x0400B254 RID: 45652
		Project_FilterDal_ResourceAssignmentDataSetResourceAssignment_Security,
		// Token: 0x0400B255 RID: 45653
		Project_FilterDal_ResourceDataSetResources,
		// Token: 0x0400B256 RID: 45654
		Project_FilterDal_ResourceDataSetResources_Security,
		// Token: 0x0400B257 RID: 45655
		Project_FilterDal_ResourcePlanDataSetPlanResources,
		// Token: 0x0400B258 RID: 45656
		Project_FilterDal_ResourcePlanDataSetPlanResources_Security,
		// Token: 0x0400B259 RID: 45657
		Project_Queue_ACProjectSave,
		// Token: 0x0400B25A RID: 45658
		Project_Queue_ActiveMonitorCheck,
		// Token: 0x0400B25B RID: 45659
		Project_Queue_AdSyncERP,
		// Token: 0x0400B25C RID: 45660
		Project_Queue_AdSyncGroup,
		// Token: 0x0400B25D RID: 45661
		Project_Queue_AnalysisCreate,
		// Token: 0x0400B25E RID: 45662
		Project_Queue_AnalysisDelete,
		// Token: 0x0400B25F RID: 45663
		Project_Queue_AnalysisUpdate,
		// Token: 0x0400B260 RID: 45664
		Project_Queue_ArchiveCategories,
		// Token: 0x0400B261 RID: 45665
		Project_Queue_ArchiveCustomFields,
		// Token: 0x0400B262 RID: 45666
		Project_Queue_ArchiveGlobalProject,
		// Token: 0x0400B263 RID: 45667
		Project_Queue_ArchiveResources,
		// Token: 0x0400B264 RID: 45668
		Project_Queue_ArchiveViews,
		// Token: 0x0400B265 RID: 45669
		Project_Queue_BumpPriority,
		// Token: 0x0400B266 RID: 45670
		Project_Queue_CBSProjRendezvous,
		// Token: 0x0400B267 RID: 45671
		Project_Queue_CBSRequest,
		// Token: 0x0400B268 RID: 45672
		Project_Queue_CBSTsRendezvous,
		// Token: 0x0400B269 RID: 45673
		Project_Queue_CreateWssSite,
		// Token: 0x0400B26A RID: 45674
		Project_Queue_DeleteWssSite,
		// Token: 0x0400B26B RID: 45675
		Project_Queue_ExchangeCalOofSync,
		// Token: 0x0400B26C RID: 45676
		Project_Queue_ExchangeSyncTasks,
		// Token: 0x0400B26D RID: 45677
		Project_Queue_LastMessage,
		// Token: 0x0400B26E RID: 45678
		Project_Queue_ManagedModeTaskSynchronization,
		// Token: 0x0400B26F RID: 45679
		Project_Queue_NotificationMessage,
		// Token: 0x0400B270 RID: 45680
		Project_Queue_OptimizerSolutionCreate,
		// Token: 0x0400B271 RID: 45681
		Project_Queue_OptimizerSolutionDelete,
		// Token: 0x0400B272 RID: 45682
		Project_Queue_PDPUpdateProjectImpacts,
		// Token: 0x0400B273 RID: 45683
		Project_Queue_PeriodicTasks,
		// Token: 0x0400B274 RID: 45684
		Project_Queue_PlannerSolutionCreate,
		// Token: 0x0400B275 RID: 45685
		Project_Queue_PlannerSolutionDelete,
		// Token: 0x0400B276 RID: 45686
		Project_Queue_PreparePSPermissionSynchronization,
		// Token: 0x0400B277 RID: 45687
		Project_Queue_PreparePSProjectPermissionSynchronization,
		// Token: 0x0400B278 RID: 45688
		Project_Queue_ProjectArchive,
		// Token: 0x0400B279 RID: 45689
		Project_Queue_ProjectArchiveRetentionDelete,
		// Token: 0x0400B27A RID: 45690
		Project_Queue_ProjectCheckIn,
		// Token: 0x0400B27B RID: 45691
		Project_Queue_ProjectCreate,
		// Token: 0x0400B27C RID: 45692
		Project_Queue_ProjectDelete,
		// Token: 0x0400B27D RID: 45693
		Project_Queue_ProjectImportTaskList,
		// Token: 0x0400B27E RID: 45694
		Project_Queue_ProjectPublish,
		// Token: 0x0400B27F RID: 45695
		Project_Queue_ProjectPublish_AcquireWriteLockMessage,
		// Token: 0x0400B280 RID: 45696
		Project_Queue_ProjectPublish_AddIdeaListLinkMessage,
		// Token: 0x0400B281 RID: 45697
		Project_Queue_ProjectPublish_BuildTaskHierarchyMessage,
		// Token: 0x0400B282 RID: 45698
		Project_Queue_ProjectPublish_CheckProjectCurrencyPolicyMessage,
		// Token: 0x0400B283 RID: 45699
		Project_Queue_ProjectPublish_CheckValidWssUrlMessage,
		// Token: 0x0400B284 RID: 45700
		Project_Queue_ProjectPublish_CheckWssSiteExistsMessage,
		// Token: 0x0400B285 RID: 45701
		Project_Queue_ProjectPublish_ConflictResolutionMessage,
		// Token: 0x0400B286 RID: 45702
		Project_Queue_ProjectPublish_ExchangeSyncPublishingMessage,
		// Token: 0x0400B287 RID: 45703
		Project_Queue_ProjectPublish_FixupLinksFieldMessage,
		// Token: 0x0400B288 RID: 45704
		Project_Queue_ProjectPublish_FixupOlpDataMessage,
		// Token: 0x0400B289 RID: 45705
		Project_Queue_ProjectPublish_FullPublishDeleteMessage,
		// Token: 0x0400B28A RID: 45706
		Project_Queue_ProjectPublish_GetProjectTypeMessage,
		// Token: 0x0400B28B RID: 45707
		Project_Queue_ProjectPublish_GetPublishRevCounterProjectPublishMessage,
		// Token: 0x0400B28C RID: 45708
		Project_Queue_ProjectPublish_MiscellaneousPublishMessage,
		// Token: 0x0400B28D RID: 45709
		Project_Queue_ProjectPublish_ProjectPostPublishEventMessage,
		// Token: 0x0400B28E RID: 45710
		Project_Queue_ProjectPublish_ProjectPrePublishEventMessage,
		// Token: 0x0400B28F RID: 45711
		Project_Queue_ProjectPublish_ProjectPublishParamsMessage,
		// Token: 0x0400B290 RID: 45712
		Project_Queue_ProjectPublish_PublishProjectMessage,
		// Token: 0x0400B291 RID: 45713
		Project_Queue_ProjectPublish_ReleaseWriteLockMessage,
		// Token: 0x0400B292 RID: 45714
		Project_Queue_ProjectPublish_SetAssignmentsSavedConflictFlagMessage,
		// Token: 0x0400B293 RID: 45715
		Project_Queue_ProjectPublish_SetLastPublishedMessage,
		// Token: 0x0400B294 RID: 45716
		Project_Queue_ProjectPublish_SetPublishStatusMessage,
		// Token: 0x0400B295 RID: 45717
		Project_Queue_ProjectPublish_SpawnCreateWssSiteMessage,
		// Token: 0x0400B296 RID: 45718
		Project_Queue_ProjectPublish_SpawnRDSMessage,
		// Token: 0x0400B297 RID: 45719
		Project_Queue_ProjectPublish_SpawnUpdateTaskListMessage,
		// Token: 0x0400B298 RID: 45720
		Project_Queue_ProjectPublish_SubwebFixupMessage,
		// Token: 0x0400B299 RID: 45721
		Project_Queue_ProjectPublish_UpdatePublishStaleFlagMessage,
		// Token: 0x0400B29A RID: 45722
		Project_Queue_ProjectPublish_UpdateSRAMessage,
		// Token: 0x0400B29B RID: 45723
		Project_Queue_ProjectPublish_UpdateWSSCountersMessage,
		// Token: 0x0400B29C RID: 45724
		Project_Queue_ProjectPublish_VerifyPublishedProjectExistsMessage,
		// Token: 0x0400B29D RID: 45725
		Project_Queue_ProjectPublish_VerifyWorkingProjectExistsMessage,
		// Token: 0x0400B29E RID: 45726
		Project_Queue_ProjectPublishSummary,
		// Token: 0x0400B29F RID: 45727
		Project_Queue_ProjectRename,
		// Token: 0x0400B2A0 RID: 45728
		Project_Queue_ProjectRestore,
		// Token: 0x0400B2A1 RID: 45729
		Project_Queue_ProjectUpdate,
		// Token: 0x0400B2A2 RID: 45730
		Project_Queue_ProjectUpdateTeam,
		// Token: 0x0400B2A3 RID: 45731
		Project_Queue_PSPermissionSynchronizeProjectSite,
		// Token: 0x0400B2A4 RID: 45732
		Project_Queue_PSPermissionSynchronizePWASite,
		// Token: 0x0400B2A5 RID: 45733
		Project_Queue_PublishNotifications,
		// Token: 0x0400B2A6 RID: 45734
		Project_Queue_QueueCleanup,
		// Token: 0x0400B2A7 RID: 45735
		Project_Queue_ReportEptSync,
		// Token: 0x0400B2A8 RID: 45736
		Project_Queue_ReportingAttributeCubeDepartmentSync,
		// Token: 0x0400B2A9 RID: 45737
		Project_Queue_ReportingAttributeCubeSettingsSync,
		// Token: 0x0400B2AA RID: 45738
		Project_Queue_ReportingBaseCalendarSync,
		// Token: 0x0400B2AB RID: 45739
		Project_Queue_ReportingCustomFieldMetadataSync,
		// Token: 0x0400B2AC RID: 45740
		Project_Queue_ReportingEntityUserViewRefresh,
		// Token: 0x0400B2AD RID: 45741
		Project_Queue_ReportingFiscalPeriodsSync,
		// Token: 0x0400B2AE RID: 45742
		Project_Queue_ReportingLookupTableSync,
		// Token: 0x0400B2AF RID: 45743
		Project_Queue_ReportingOlapDatabaseSettingsSync,
		// Token: 0x0400B2B0 RID: 45744
		Project_Queue_ReportingProjectDelete,
		// Token: 0x0400B2B1 RID: 45745
		Project_Queue_ReportingProjectPublish,
		// Token: 0x0400B2B2 RID: 45746
		Project_Queue_ReportingRefresh,
		// Token: 0x0400B2B3 RID: 45747
		Project_Queue_ReportingResourcesCapacityRangeSync,
		// Token: 0x0400B2B4 RID: 45748
		Project_Queue_ReportingResourceSync,
		// Token: 0x0400B2B5 RID: 45749
		Project_Queue_ReportingSolutionCommitedDecisionSync,
		// Token: 0x0400B2B6 RID: 45750
		Project_Queue_ReportingSummaryPublish,
		// Token: 0x0400B2B7 RID: 45751
		Project_Queue_ReportingSyncGlobalData,
		// Token: 0x0400B2B8 RID: 45752
		Project_Queue_ReportingTimesheetAdjust,
		// Token: 0x0400B2B9 RID: 45753
		Project_Queue_ReportingTimesheetAssignmentsRefresh,
		// Token: 0x0400B2BA RID: 45754
		Project_Queue_ReportingTimesheetAssignmentsUpgrade,
		// Token: 0x0400B2BB RID: 45755
		Project_Queue_ReportingTimesheetClassSync,
		// Token: 0x0400B2BC RID: 45756
		Project_Queue_ReportingTimesheetDelete,
		// Token: 0x0400B2BD RID: 45757
		Project_Queue_ReportingTimesheetPeriodDelete,
		// Token: 0x0400B2BE RID: 45758
		Project_Queue_ReportingTimesheetPeriodSync,
		// Token: 0x0400B2BF RID: 45759
		Project_Queue_ReportingTimesheetProjectAggregation,
		// Token: 0x0400B2C0 RID: 45760
		Project_Queue_ReportingTimesheetSave,
		// Token: 0x0400B2C1 RID: 45761
		Project_Queue_ReportingTimesheetStatusSync,
		// Token: 0x0400B2C2 RID: 45762
		Project_Queue_ReportingWSSDeliverableSync,
		// Token: 0x0400B2C3 RID: 45763
		Project_Queue_ReportingWSSDocSync,
		// Token: 0x0400B2C4 RID: 45764
		Project_Queue_ReportingWSSIssueSync,
		// Token: 0x0400B2C5 RID: 45765
		Project_Queue_ReportingWSSRiskSync,
		// Token: 0x0400B2C6 RID: 45766
		Project_Queue_ReportingWSSSync,
		// Token: 0x0400B2C7 RID: 45767
		Project_Queue_ResourcePlanCheckIn,
		// Token: 0x0400B2C8 RID: 45768
		Project_Queue_ResourcePlanDelete,
		// Token: 0x0400B2C9 RID: 45769
		Project_Queue_ResourcePlanMigrate,
		// Token: 0x0400B2CA RID: 45770
		Project_Queue_ResourcePlanPublish,
		// Token: 0x0400B2CB RID: 45771
		Project_Queue_ResourcePlanSave,
		// Token: 0x0400B2CC RID: 45772
		Project_Queue_RestoreCategories,
		// Token: 0x0400B2CD RID: 45773
		Project_Queue_RestoreCustomFields,
		// Token: 0x0400B2CE RID: 45774
		Project_Queue_RestoreGlobalProject,
		// Token: 0x0400B2CF RID: 45775
		Project_Queue_RestoreResources,
		// Token: 0x0400B2D0 RID: 45776
		Project_Queue_RestoreViews,
		// Token: 0x0400B2D1 RID: 45777
		Project_Queue_RulesProcessAll,
		// Token: 0x0400B2D2 RID: 45778
		Project_Queue_RulesProcessAllAutoForManager,
		// Token: 0x0400B2D3 RID: 45779
		Project_Queue_RulesProcessAllForManager,
		// Token: 0x0400B2D4 RID: 45780
		Project_Queue_RulesProcessSingleForManager,
		// Token: 0x0400B2D5 RID: 45781
		Project_Queue_ScheduleWebPartSave,
		// Token: 0x0400B2D6 RID: 45782
		Project_Queue_StatusApproval,
		// Token: 0x0400B2D7 RID: 45783
		Project_Queue_TimerMessage,
		// Token: 0x0400B2D8 RID: 45784
		Project_Queue_TimesheetDelete,
		// Token: 0x0400B2D9 RID: 45785
		Project_Queue_TimesheetLineApproval,
		// Token: 0x0400B2DA RID: 45786
		Project_Queue_TimesheetMessage,
		// Token: 0x0400B2DB RID: 45787
		Project_Queue_TimesheetRecall,
		// Token: 0x0400B2DC RID: 45788
		Project_Queue_TimesheetReview,
		// Token: 0x0400B2DD RID: 45789
		Project_Queue_TimesheetSubmit,
		// Token: 0x0400B2DE RID: 45790
		Project_Queue_TimesheetUpdate,
		// Token: 0x0400B2DF RID: 45791
		Project_Queue_TimeSheetUpdateResourceNonWorkingTime,
		// Token: 0x0400B2E0 RID: 45792
		Project_Queue_UpdateProjectSitePath,
		// Token: 0x0400B2E1 RID: 45793
		Project_Queue_WorkflowChangeWorkflow,
		// Token: 0x0400B2E2 RID: 45794
		Project_Queue_WorkflowCommitNotify,
		// Token: 0x0400B2E3 RID: 45795
		Project_Queue_WorkflowStartWorkflow,
		// Token: 0x0400B2E4 RID: 45796
		Project_Service_CancelCorrelation,
		// Token: 0x0400B2E5 RID: 45797
		Project_Service_CheckInCalendars,
		// Token: 0x0400B2E6 RID: 45798
		Project_Service_CheckInLookupTables,
		// Token: 0x0400B2E7 RID: 45799
		Project_Service_CheckInProject,
		// Token: 0x0400B2E8 RID: 45800
		Project_Service_CheckInResources,
		// Token: 0x0400B2E9 RID: 45801
		Project_Service_CheckMaster,
		// Token: 0x0400B2EA RID: 45802
		Project_Service_CheckOutLookupTables,
		// Token: 0x0400B2EB RID: 45803
		Project_Service_CheckOutProject,
		// Token: 0x0400B2EC RID: 45804
		Project_Service_CheckOutProject2,
		// Token: 0x0400B2ED RID: 45805
		Project_Service_CheckOutResources,
		// Token: 0x0400B2EE RID: 45806
		Project_Service_CheckSubmittedStatusApprovals,
		// Token: 0x0400B2EF RID: 45807
		Project_Service_CheckUserGlobalPermission,
		// Token: 0x0400B2F0 RID: 45808
		Project_Service_CheckUserProjectPermissions,
		// Token: 0x0400B2F1 RID: 45809
		Project_Service_ConvertGroup,
		// Token: 0x0400B2F2 RID: 45810
		Project_Service_DeleteLookupTables,
		// Token: 0x0400B2F3 RID: 45811
		Project_Service_DeleteWebObject,
		// Token: 0x0400B2F4 RID: 45812
		Project_Service_DeleteWebObjectLink,
		// Token: 0x0400B2F5 RID: 45813
		Project_Service_GetAllProjects,
		// Token: 0x0400B2F6 RID: 45814
		Project_Service_GetCommitmentProjects,
		// Token: 0x0400B2F7 RID: 45815
		Project_Service_GetEGlobalProjectGuid,
		// Token: 0x0400B2F8 RID: 45816
		Project_Service_GetJobCompletionState,
		// Token: 0x0400B2F9 RID: 45817
		Project_Service_GetMatchingResources,
		// Token: 0x0400B2FA RID: 45818
		Project_Service_GetProjectLookupTableValues,
		// Token: 0x0400B2FB RID: 45819
		Project_Service_GetProjectServerSettings,
		// Token: 0x0400B2FC RID: 45820
		Project_Service_GetProposedJobWaitTime,
		// Token: 0x0400B2FD RID: 45821
		Project_Service_GetQueuedJobStatus,
		// Token: 0x0400B2FE RID: 45822
		Project_Service_GetResourcePlanMigrationStatusSummary,
		// Token: 0x0400B2FF RID: 45823
		Project_Service_GetResourceUids,
		// Token: 0x0400B300 RID: 45824
		Project_Service_GetResPlanMigrateInfoForProject,
		// Token: 0x0400B301 RID: 45825
		Project_Service_GetServerTrackingMethodInfo,
		// Token: 0x0400B302 RID: 45826
		Project_Service_GetSupportedDataFormatVersions,
		// Token: 0x0400B303 RID: 45827
		Project_Service_GetTeamBuilderEntResourcesAndAvailability,
		// Token: 0x0400B304 RID: 45828
		Project_Service_GetWinProjInitializationData,
		// Token: 0x0400B305 RID: 45829
		Project_Service_GetWinprojURLs,
		// Token: 0x0400B306 RID: 45830
		Project_Service_GetWinprojURLs2,
		// Token: 0x0400B307 RID: 45831
		Project_Service_GetWinprojURLs3,
		// Token: 0x0400B308 RID: 45832
		Project_Service_GetWSSVServerURL,
		// Token: 0x0400B309 RID: 45833
		Project_Service_GetWSSVServerURLs,
		// Token: 0x0400B30A RID: 45834
		Project_Service_IsGlobalPermissionDeniedOnUser,
		// Token: 0x0400B30B RID: 45835
		Project_Service_IsMemberOfGroup,
		// Token: 0x0400B30C RID: 45836
		Project_Service_IsMyFailedSaveJobBlockingCorrelation,
		// Token: 0x0400B30D RID: 45837
		Project_Service_LinkCommitmentToProjectOrTask,
		// Token: 0x0400B30E RID: 45838
		Project_Service_LinkWebObjectToProjectOrTask,
		// Token: 0x0400B30F RID: 45839
		Project_Service_ListUserAssignableResources,
		// Token: 0x0400B310 RID: 45840
		Project_Service_ManagerReadView,
		// Token: 0x0400B311 RID: 45841
		Project_Service_MigrateResPlanForProject,
		// Token: 0x0400B312 RID: 45842
		Project_Service_Ping,
		// Token: 0x0400B313 RID: 45843
		Project_Service_PostReadProject2,
		// Token: 0x0400B314 RID: 45844
		Project_Service_PostSaveProject2,
		// Token: 0x0400B315 RID: 45845
		Project_Service_PreReadProject,
		// Token: 0x0400B316 RID: 45846
		Project_Service_PreReadProject2,
		// Token: 0x0400B317 RID: 45847
		Project_Service_PreSaveProject2,
		// Token: 0x0400B318 RID: 45848
		Project_Service_QueueApplyStatusApprovalsForProject,
		// Token: 0x0400B319 RID: 45849
		Project_Service_QueueDeleteProjects,
		// Token: 0x0400B31A RID: 45850
		Project_Service_QueuePublishWinProj,
		// Token: 0x0400B31B RID: 45851
		Project_Service_QueueRenameProject,
		// Token: 0x0400B31C RID: 45852
		Project_Service_ReadAllDeliverables,
		// Token: 0x0400B31D RID: 45853
		Project_Service_ReadAvailableEnterpriseProjectTypesJsonString,
		// Token: 0x0400B31E RID: 45854
		Project_Service_ReadCalendar,
		// Token: 0x0400B31F RID: 45855
		Project_Service_ReadCustomFields,
		// Token: 0x0400B320 RID: 45856
		Project_Service_ReadDeliverable,
		// Token: 0x0400B321 RID: 45857
		Project_Service_ReadEngagementsForProject,
		// Token: 0x0400B322 RID: 45858
		Project_Service_ReadEngagementsForResources,
		// Token: 0x0400B323 RID: 45859
		Project_Service_ReadEnterpriseProjectType,
		// Token: 0x0400B324 RID: 45860
		Project_Service_ReadEnterpriseResourceAndSRAData2,
		// Token: 0x0400B325 RID: 45861
		Project_Service_ReadGroup,
		// Token: 0x0400B326 RID: 45862
		Project_Service_ReadLookupTablesByUids,
		// Token: 0x0400B327 RID: 45863
		Project_Service_ReadProjectCoreData,
		// Token: 0x0400B328 RID: 45864
		Project_Service_ReadProjectCoreData2,
		// Token: 0x0400B329 RID: 45865
		Project_Service_ReadProjectDeliverableSettings,
		// Token: 0x0400B32A RID: 45866
		Project_Service_ReadProjectJobStatus,
		// Token: 0x0400B32B RID: 45867
		Project_Service_ReadProjectNonCoreData,
		// Token: 0x0400B32C RID: 45868
		Project_Service_ReadProjectNonCoreData2,
		// Token: 0x0400B32D RID: 45869
		Project_Service_ReadProjectStatus,
		// Token: 0x0400B32E RID: 45870
		Project_Service_ReadProjectsWSSData,
		// Token: 0x0400B32F RID: 45871
		Project_Service_ReadResource,
		// Token: 0x0400B330 RID: 45872
		Project_Service_ReadResourceAuthorization,
		// Token: 0x0400B331 RID: 45873
		Project_Service_ReadSchedulingContext,
		// Token: 0x0400B332 RID: 45874
		Project_Service_ReadWssData,
		// Token: 0x0400B333 RID: 45875
		Project_Service_ReadWssSettingsWinProj,
		// Token: 0x0400B334 RID: 45876
		Project_Service_RecordClientPerformanceMetrics,
		// Token: 0x0400B335 RID: 45877
		Project_Service_RequestProgressInformation,
		// Token: 0x0400B336 RID: 45878
		Project_Service_SaveProject2,
		// Token: 0x0400B337 RID: 45879
		Project_Service_SetUserNTAccount,
		// Token: 0x0400B338 RID: 45880
		Project_Service_SubmitStatusForResource,
		// Token: 0x0400B339 RID: 45881
		Project_Service_SyncReportingDBWithGlobalData,
		// Token: 0x0400B33A RID: 45882
		Project_Service_UnlinkCommitmentFromProject,
		// Token: 0x0400B33B RID: 45883
		Project_Service_UpdateCustomFields,
		// Token: 0x0400B33C RID: 45884
		Project_Service_UpdateEngagementsForProject,
		// Token: 0x0400B33D RID: 45885
		Project_Service_UpdateEngagementsForResources,
		// Token: 0x0400B33E RID: 45886
		Project_Service_UpdateLookupTables,
		// Token: 0x0400B33F RID: 45887
		Project_Service_UpdateResources,
		// Token: 0x0400B340 RID: 45888
		Project_Service_ValidateProjectWorkspacePath,
		// Token: 0x0400B341 RID: 45889
		Project_Service_WriteCalendar,
		// Token: 0x0400B342 RID: 45890
		Project_SqlBatchRequest_ProjectPublisher_MSP_CLEAR_PENDING_PUBLISH,
		// Token: 0x0400B343 RID: 45891
		Project_SqlBatchRequest_ProjectPublisher_MSP_DELETE_ENTITY_LINKS_FOR_PROJECT_PUBLISH,
		// Token: 0x0400B344 RID: 45892
		Project_SqlBatchRequest_ProjectPublisher_MSP_DELETE_TASK_PLAN_LINKS_FOR_PROJECT_PUBLISH,
		// Token: 0x0400B345 RID: 45893
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENT_BASELINES_DELETES,
		// Token: 0x0400B346 RID: 45894
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENT_BASELINES_INSERT,
		// Token: 0x0400B347 RID: 45895
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENT_BASELINES_SHADOW,
		// Token: 0x0400B348 RID: 45896
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENT_BASELINES_UPDATE,
		// Token: 0x0400B349 RID: 45897
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_DELETES,
		// Token: 0x0400B34A RID: 45898
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_INSERT,
		// Token: 0x0400B34B RID: 45899
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SAVED_DELETES,
		// Token: 0x0400B34C RID: 45900
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SAVED_INSERT,
		// Token: 0x0400B34D RID: 45901
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SAVED_UPDATE,
		// Token: 0x0400B34E RID: 45902
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SHADOW,
		// Token: 0x0400B34F RID: 45903
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_DELETES,
		// Token: 0x0400B350 RID: 45904
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_SUBMITTED_UPDATE,
		// Token: 0x0400B351 RID: 45905
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSIGNMENTS_UPDATE,
		// Token: 0x0400B352 RID: 45906
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_DELETES,
		// Token: 0x0400B353 RID: 45907
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_INSERT,
		// Token: 0x0400B354 RID: 45908
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_DELETES,
		// Token: 0x0400B355 RID: 45909
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_INSERT,
		// Token: 0x0400B356 RID: 45910
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SAVED_UPDATE,
		// Token: 0x0400B357 RID: 45911
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_SHADOW,
		// Token: 0x0400B358 RID: 45912
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_ASSN_CUSTOM_FIELDS_VALUES_UPDATE,
		// Token: 0x0400B359 RID: 45913
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_LINKS_DELETES,
		// Token: 0x0400B35A RID: 45914
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_LINKS_INSERT,
		// Token: 0x0400B35B RID: 45915
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_LINKS_SHADOW,
		// Token: 0x0400B35C RID: 45916
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_LINKS_UPDATE,
		// Token: 0x0400B35D RID: 45917
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_DELETES,
		// Token: 0x0400B35E RID: 45918
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_INSERT,
		// Token: 0x0400B35F RID: 45919
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_SHADOW,
		// Token: 0x0400B360 RID: 45920
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_CUSTOM_FIELDS_VALUES_UPDATE,
		// Token: 0x0400B361 RID: 45921
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_HIERARCHIES_DELETES,
		// Token: 0x0400B362 RID: 45922
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_HIERARCHIES_INSERT,
		// Token: 0x0400B363 RID: 45923
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_HIERARCHIES_SHADOW,
		// Token: 0x0400B364 RID: 45924
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_HIERARCHIES_UPDATE,
		// Token: 0x0400B365 RID: 45925
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_DELETES,
		// Token: 0x0400B366 RID: 45926
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_INSERT,
		// Token: 0x0400B367 RID: 45927
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_SHADOW,
		// Token: 0x0400B368 RID: 45928
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJ_RES_CUSTOM_FIELDS_VALUES_UPDATE,
		// Token: 0x0400B369 RID: 45929
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CALENDARS_DELETES,
		// Token: 0x0400B36A RID: 45930
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CALENDARS_INSERT,
		// Token: 0x0400B36B RID: 45931
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CALENDARS_SHADOW,
		// Token: 0x0400B36C RID: 45932
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CALENDARS_UPDATE,
		// Token: 0x0400B36D RID: 45933
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_DELETES,
		// Token: 0x0400B36E RID: 45934
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_INSERT,
		// Token: 0x0400B36F RID: 45935
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_SHADOW,
		// Token: 0x0400B370 RID: 45936
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_UPDATE,
		// Token: 0x0400B371 RID: 45937
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_FRONT_END_DELETES,
		// Token: 0x0400B372 RID: 45938
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_FRONT_END_INSERT,
		// Token: 0x0400B373 RID: 45939
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_FRONT_END_SHADOW,
		// Token: 0x0400B374 RID: 45940
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_FRONT_END_UPDATE,
		// Token: 0x0400B375 RID: 45941
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_IMPACT_VALUES_DELETES,
		// Token: 0x0400B376 RID: 45942
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_IMPACT_VALUES_INSERT,
		// Token: 0x0400B377 RID: 45943
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_DELETES,
		// Token: 0x0400B378 RID: 45944
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_INSERT,
		// Token: 0x0400B379 RID: 45945
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_SHADOW,
		// Token: 0x0400B37A RID: 45946
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_MASKS_UPDATE,
		// Token: 0x0400B37B RID: 45947
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_DELETES,
		// Token: 0x0400B37C RID: 45948
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_INSERT,
		// Token: 0x0400B37D RID: 45949
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_SHADOW,
		// Token: 0x0400B37E RID: 45950
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLE_STRUCTURES_UPDATE,
		// Token: 0x0400B37F RID: 45951
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLES_DELETES,
		// Token: 0x0400B380 RID: 45952
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLES_INSERT,
		// Token: 0x0400B381 RID: 45953
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLES_SHADOW,
		// Token: 0x0400B382 RID: 45954
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_LOOKUP_TABLES_UPDATE,
		// Token: 0x0400B383 RID: 45955
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_DELETES,
		// Token: 0x0400B384 RID: 45956
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_INSERT,
		// Token: 0x0400B385 RID: 45957
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_SHADOW,
		// Token: 0x0400B386 RID: 45958
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCE_BASELINES_UPDATE,
		// Token: 0x0400B387 RID: 45959
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCES_DELETES,
		// Token: 0x0400B388 RID: 45960
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCES_INSERT,
		// Token: 0x0400B389 RID: 45961
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCES_SHADOW,
		// Token: 0x0400B38A RID: 45962
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECT_RESOURCES_UPDATE,
		// Token: 0x0400B38B RID: 45963
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECTS_INSERT,
		// Token: 0x0400B38C RID: 45964
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECTS_SHADOW,
		// Token: 0x0400B38D RID: 45965
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_PROJECTS_UPDATE,
		// Token: 0x0400B38E RID: 45966
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_BASELINES_DELETES,
		// Token: 0x0400B38F RID: 45967
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_BASELINES_INSERT,
		// Token: 0x0400B390 RID: 45968
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_BASELINES_SHADOW,
		// Token: 0x0400B391 RID: 45969
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_BASELINES_UPDATE,
		// Token: 0x0400B392 RID: 45970
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_DELETES,
		// Token: 0x0400B393 RID: 45971
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_INSERT,
		// Token: 0x0400B394 RID: 45972
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_SHADOW,
		// Token: 0x0400B395 RID: 45973
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASK_CUSTOM_FIELDS_VALUES_UPDATE,
		// Token: 0x0400B396 RID: 45974
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_DELETES,
		// Token: 0x0400B397 RID: 45975
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_INSERT,
		// Token: 0x0400B398 RID: 45976
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SAVED_DELETES,
		// Token: 0x0400B399 RID: 45977
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SAVED_INSERT,
		// Token: 0x0400B39A RID: 45978
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SAVED_UPDATE,
		// Token: 0x0400B39B RID: 45979
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SHADOW,
		// Token: 0x0400B39C RID: 45980
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SUBMITTED_DELETES,
		// Token: 0x0400B39D RID: 45981
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_SUBMITTED_UPDATE,
		// Token: 0x0400B39E RID: 45982
		Project_SqlBatchRequest_ProjectPublisher_MSP_PUBLISH_TASKS_UPDATE,
		// Token: 0x0400B39F RID: 45983
		Publishing_PageRender_PostAuthorizeRequestHandler,
		// Token: 0x0400B3A0 RID: 45984
		Racer_Download_CumulativePackage,
		// Token: 0x0400B3A1 RID: 45985
		Racer_Download_SingleExperiment,
		// Token: 0x0400B3A2 RID: 45986
		SOXPublishing_EmbeddableService_CheckTenantUserPermission,
		// Token: 0x0400B3A3 RID: 45987
		SOXPublishing_EmbeddableService_GetEmbedDataForOEmbed,
		// Token: 0x0400B3A4 RID: 45988
		SOXPublishing_EmbeddableService_GetEmbedDataForBingPreview,
		// Token: 0x0400B3A5 RID: 45989
		SOXPublishing_EmbeddableService_GetEmbedDataForSPDoc,
		// Token: 0x0400B3A6 RID: 45990
		SOXPublishing_EmbeddableService_GetEmbedDataForSPEventPage,
		// Token: 0x0400B3A7 RID: 45991
		SOXPublishing_EmbeddableService_GetEmbedDataForSPO365Video,
		// Token: 0x0400B3A8 RID: 45992
		SOXPublishing_EmbeddableService_GetEmbedDataForSPPage,
		// Token: 0x0400B3A9 RID: 45993
		SOXPublishing_EmbeddableService_Overall,
		// Token: 0x0400B3AA RID: 45994
		SOXPublishing_EmbeddableService_Redirect,
		// Token: 0x0400B3AB RID: 45995
		Search_Default_Default,
		// Token: 0x0400B3AC RID: 45996
		Search_Executor_AsyncExecute,
		// Token: 0x0400B3AD RID: 45997
		Search_Executor_Execute,
		// Token: 0x0400B3AE RID: 45998
		Search_Executor_BatchExecute,
		// Token: 0x0400B3AF RID: 45999
		Search_Executor_ClientExecute,
		// Token: 0x0400B3B0 RID: 46000
		Search_Executor_InternalExecute,
		// Token: 0x0400B3B1 RID: 46001
		Search_Executor_PreExecute,
		// Token: 0x0400B3B2 RID: 46002
		Search_Executor_BatchPreExecute,
		// Token: 0x0400B3B3 RID: 46003
		Search_Executor_PostExecute,
		// Token: 0x0400B3B4 RID: 46004
		Search_MultiGeo_ApiEchoRequest,
		// Token: 0x0400B3B5 RID: 46005
		Search_MultiGeo_ApiExtendedEchoRequest,
		// Token: 0x0400B3B6 RID: 46006
		Search_MultiGeo_ApiForwardedRequest,
		// Token: 0x0400B3B7 RID: 46007
		Search_MultiGeo_ApiFullEchoRequest,
		// Token: 0x0400B3B8 RID: 46008
		Search_MultiGeo_ApiFullExtendedEchoRequest,
		// Token: 0x0400B3B9 RID: 46009
		Search_MultiGeo_EstsAuth,
		// Token: 0x0400B3BA RID: 46010
		Search_MultiGeo_Default,
		// Token: 0x0400B3BB RID: 46011
		Search_MultiGeo_EchoRequest,
		// Token: 0x0400B3BC RID: 46012
		Search_MultiGeo_ExtendedEchoRequest,
		// Token: 0x0400B3BD RID: 46013
		Search_MultiGeo_ForwardedRequest,
		// Token: 0x0400B3BE RID: 46014
		Search_MultiGeo_FullEchoRequest,
		// Token: 0x0400B3BF RID: 46015
		Search_MultiGeo_FullExtendedEchoRequest,
		// Token: 0x0400B3C0 RID: 46016
		Search_MultiGeo_SSAProxyClientE2E,
		// Token: 0x0400B3C1 RID: 46017
		Search_MultiGeo_SubstrateQuery,
		// Token: 0x0400B3C2 RID: 46018
		Search_MultiGeo_TenantInstanceInfo,
		// Token: 0x0400B3C3 RID: 46019
		Search_MultiGeo_XapEchoRequest,
		// Token: 0x0400B3C4 RID: 46020
		Search_MultiGeo_XapExtendedEchoRequest,
		// Token: 0x0400B3C5 RID: 46021
		Search_MultiGeo_XapForwardedRequest,
		// Token: 0x0400B3C6 RID: 46022
		Search_MultiGeo_XapFullEchoRequest,
		// Token: 0x0400B3C7 RID: 46023
		Search_MultiGeo_XapFullExtendedEchoRequest,
		// Token: 0x0400B3C8 RID: 46024
		Search_PersonalRelevance_ApiForwardedRequest,
		// Token: 0x0400B3C9 RID: 46025
		Search_PersonalRelevance_ApiFullEchoRequest,
		// Token: 0x0400B3CA RID: 46026
		Search_PersonalRelevance_Default,
		// Token: 0x0400B3CB RID: 46027
		Search_PersonalRelevance_ForwardedRequest,
		// Token: 0x0400B3CC RID: 46028
		Search_PersonalRelevance_FullEchoRequest,
		// Token: 0x0400B3CD RID: 46029
		Search_PersonalRelevance_XapForwardedRequest,
		// Token: 0x0400B3CE RID: 46030
		Search_PersonalRelevance_XapFullEchoRequest,
		// Token: 0x0400B3CF RID: 46031
		Search_ServiceApplicationProxy_Default,
		// Token: 0x0400B3D0 RID: 46032
		Search_ServiceApplicationProxy_Local,
		// Token: 0x0400B3D1 RID: 46033
		Search_ServiceApplicationProxy_M2N,
		// Token: 0x0400B3D2 RID: 46034
		Search_ServiceApplicationProxy_MultiGeo,
		// Token: 0x0400B3D3 RID: 46035
		Search_ServiceApplicationProxy_PersonalRelevance,
		// Token: 0x0400B3D4 RID: 46036
		Search_ServiceApplicationProxy_SPHome,
		// Token: 0x0400B3D5 RID: 46037
		Search_ServiceApplicationProxy_Substrate,
		// Token: 0x0400B3D6 RID: 46038
		Search_ServiceApplicationProxy_TenantShard,
		// Token: 0x0400B3D7 RID: 46039
		Search_SpHomeSearch_Default,
		// Token: 0x0400B3D8 RID: 46040
		Search_SpHomeSearch_EstsAuth,
		// Token: 0x0400B3D9 RID: 46041
		Search_SpHomeSearch_ForwardedRequest,
		// Token: 0x0400B3DA RID: 46042
		Search_SpHomeSearch_FullEchoRequest,
		// Token: 0x0400B3DB RID: 46043
		Search_SubstrateSearch_Default,
		// Token: 0x0400B3DC RID: 46044
		Search_SubstrateSearch_EstsAuth,
		// Token: 0x0400B3DD RID: 46045
		Search_SubstrateSearch_ForwardedRequest,
		// Token: 0x0400B3DE RID: 46046
		Search_SubstrateSearch_FullEchoRequest,
		// Token: 0x0400B3DF RID: 46047
		Search_TenantShardSearch_ApiForwardedRequest,
		// Token: 0x0400B3E0 RID: 46048
		Search_TenantShardSearch_ApiFullEchoRequest,
		// Token: 0x0400B3E1 RID: 46049
		Search_TenantShardSearch_ApiFullExtendedEchoRequest,
		// Token: 0x0400B3E2 RID: 46050
		Search_TenantShardSearch_Default,
		// Token: 0x0400B3E3 RID: 46051
		Search_TenantShardSearch_EstsAuth,
		// Token: 0x0400B3E4 RID: 46052
		Search_TenantShardSearch_ForwardedRequest,
		// Token: 0x0400B3E5 RID: 46053
		Search_TenantShardSearch_FullEchoRequest,
		// Token: 0x0400B3E6 RID: 46054
		Search_TenantShardSearch_FullExtendedEchoRequest,
		// Token: 0x0400B3E7 RID: 46055
		Search_TenantShardSearch_XapForwardedRequest,
		// Token: 0x0400B3E8 RID: 46056
		Search_TenantShardSearch_XapFullEchoRequest,
		// Token: 0x0400B3E9 RID: 46057
		Search_TenantShardSearch_XapFullExtendedEchoRequest,
		// Token: 0x0400B3EA RID: 46058
		SecureStore_KeyManagement_RefreshExchangeKeyStatus,
		// Token: 0x0400B3EB RID: 46059
		SecureStore_KeyManagement_MasterKeyNotFound,
		// Token: 0x0400B3EC RID: 46060
		Sharing_AccessRequest_AddNewAccessRequests,
		// Token: 0x0400B3ED RID: 46061
		Sharing_AccessRequest_MessageCard,
		// Token: 0x0400B3EE RID: 46062
		Sharing_AccessRequest_QuickActionChangeRequestStatus,
		// Token: 0x0400B3EF RID: 46063
		Sharing_AccessRequest_ResponseTime,
		// Token: 0x0400B3F0 RID: 46064
		Sharing_AccessRequest_TryGetOwnersAddresses,
		// Token: 0x0400B3F1 RID: 46065
		Sharing_AsyncWork_DoWork,
		// Token: 0x0400B3F2 RID: 46066
		Sharing_EmailAttestation_GetPortalUrlByEmail,
		// Token: 0x0400B3F3 RID: 46067
		Sharing_EmailAttestation_GetGuestUserByEmail,
		// Token: 0x0400B3F4 RID: 46068
		Sharing_EmailAttestation_GetUserByEmail,
		// Token: 0x0400B3F5 RID: 46069
		Sharing_EmailAttestation_ReAttestationRequest,
		// Token: 0x0400B3F6 RID: 46070
		Sharing_EmailAttestation_SendConfirmationCode,
		// Token: 0x0400B3F7 RID: 46071
		Sharing_OversharingOdb_GetOversharedWebInfo,
		// Token: 0x0400B3F8 RID: 46072
		Sharing_OversharingOdb_RemovePermissionForUsers,
		// Token: 0x0400B3F9 RID: 46073
		Sharing_OversharingOdb_FixPermissionInheritance,
		// Token: 0x0400B3FA RID: 46074
		Sharing_SharingEmail_PushOwnerNotification,
		// Token: 0x0400B3FB RID: 46075
		Sharing_SharingEmail_SendPeopleSharingLinkInvitation,
		// Token: 0x0400B3FC RID: 46076
		Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest,
		// Token: 0x0400B3FD RID: 46077
		Sharing_SharedWithMe_CheckUpdates,
		// Token: 0x0400B3FE RID: 46078
		Sharing_SharedWithMe_EnsureStorage,
		// Token: 0x0400B3FF RID: 46079
		Sharing_SharedWithMe_GetReferenceUpdatesInList,
		// Token: 0x0400B400 RID: 46080
		Sharing_SharedWithMe_GetSharedWithMeUsers,
		// Token: 0x0400B401 RID: 46081
		Sharing_Experiment_SendRemindEmailForUnclickSharing,
		// Token: 0x0400B402 RID: 46082
		Sharing_Experiment_AddWorkItemForRemindEmail,
		// Token: 0x0400B403 RID: 46083
		Sharing_Experiment_RemoveWorkItemForRemindEmail,
		// Token: 0x0400B404 RID: 46084
		SharePoint_Comments_AddComment,
		// Token: 0x0400B405 RID: 46085
		SharePoint_Comments_AddReply,
		// Token: 0x0400B406 RID: 46086
		SharePoint_Comments_GetLikedBy,
		// Token: 0x0400B407 RID: 46087
		SharePoint_Comments_Like,
		// Token: 0x0400B408 RID: 46088
		SharePoint_Comments_SendNotification,
		// Token: 0x0400B409 RID: 46089
		SharePoint_Comments_Unlike,
		// Token: 0x0400B40A RID: 46090
		SharePoint_DirectoryProvider_CreateDirectoryObject,
		// Token: 0x0400B40B RID: 46091
		SharePoint_FileSync_WnsQueue,
		// Token: 0x0400B40C RID: 46092
		SharePoint_FileSync_WnsSend,
		// Token: 0x0400B40D RID: 46093
		SharePoint_SitePage_GetLikedBy,
		// Token: 0x0400B40E RID: 46094
		SharePoint_SitePage_Like,
		// Token: 0x0400B40F RID: 46095
		SharePoint_SitePage_LikedByInformation,
		// Token: 0x0400B410 RID: 46096
		SharePoint_SitePage_Unlike,
		// Token: 0x0400B411 RID: 46097
		SharePoint_SitePage_SetModerationStatus,
		// Token: 0x0400B412 RID: 46098
		SharePoint_SitePage_SetCustomContentApproval,
		// Token: 0x0400B413 RID: 46099
		SharePoint_SendEmail_ToTenantAdmin,
		// Token: 0x0400B414 RID: 46100
		SharePoint_Telemetry_UseCookieForWorkloadAppTitleAttribution,
		// Token: 0x0400B415 RID: 46101
		SharePoint_Upgrade_SiteUpgrade,
		// Token: 0x0400B416 RID: 46102
		SharePoint_Upgrade_Upgrade,
		// Token: 0x0400B417 RID: 46103
		SharePoint_Flight_TimerJob,
		// Token: 0x0400B418 RID: 46104
		SiteProvisioning_Provisioning_DatabaseSelection,
		// Token: 0x0400B419 RID: 46105
		SiteProvisioning_BreakRoleInheritance_AutoBreak,
		// Token: 0x0400B41A RID: 46106
		SiteProvisioning_BreakRoleInheritance_AutoFind,
		// Token: 0x0400B41B RID: 46107
		SkySync_SyncApi_SyncVerificationThrottle,
		// Token: 0x0400B41C RID: 46108
		SkySync_SyncApi_SyncFileThrottle,
		// Token: 0x0400B41D RID: 46109
		SMART_Monitor_Alerting,
		// Token: 0x0400B41E RID: 46110
		SMART_Monitor_AutoRecovery,
		// Token: 0x0400B41F RID: 46111
		SMART_Monitor_Probing,
		// Token: 0x0400B420 RID: 46112
		SPActivities_GetFileExtendedActivities,
		// Token: 0x0400B421 RID: 46113
		SPActivities_GetRecentEditors,
		// Token: 0x0400B422 RID: 46114
		SPActivities_GetRecentEditorsNoAcl,
		// Token: 0x0400B423 RID: 46115
		SPActivities_Persist,
		// Token: 0x0400B424 RID: 46116
		SPActivities_PipelineWriteActivity,
		// Token: 0x0400B425 RID: 46117
		SPActivities_SendNotification,
		// Token: 0x0400B426 RID: 46118
		SPActivities_VisitingTime,
		// Token: 0x0400B427 RID: 46119
		SPActivities_Vroom_GetFileExtendedActivities,
		// Token: 0x0400B428 RID: 46120
		SPActivities_Vroom_VisitingTime,
		// Token: 0x0400B429 RID: 46121
		SPFX_Server_SPFxModernPageProcessRequest_beztq,
		// Token: 0x0400B42A RID: 46122
		SPHome_Notifications_ExchangeSend,
		// Token: 0x0400B42B RID: 46123
		SPHome_Notifications_GraphNotifierWIDProcessWorkItem,
		// Token: 0x0400B42C RID: 46124
		SPHome_Notifications_LokiGetRecipients,
		// Token: 0x0400B42D RID: 46125
		SPHome_Notifications_LokiSend,
		// Token: 0x0400B42E RID: 46126
		SPHome_Notifications_MicroserviceGetRecipients,
		// Token: 0x0400B42F RID: 46127
		SPHome_Notifications_MicroserviceSend,
		// Token: 0x0400B430 RID: 46128
		SPHome_Notifications_SerializerGetClaimForUser,
		// Token: 0x0400B431 RID: 46129
		SPHome_Notifications_SerializerGetClaimForSecurityGroup,
		// Token: 0x0400B432 RID: 46130
		SPHome_SharepointHome_CompletenessMicroserviceUrls,
		// Token: 0x0400B433 RID: 46131
		SPHome_SharepointHome_MicroservicePayload,
		// Token: 0x0400B434 RID: 46132
		SPHome_SharepointHome_MicroserviceToken,
		// Token: 0x0400B435 RID: 46133
		SPHome_SharepointHome_MicroserviceUrls,
		// Token: 0x0400B436 RID: 46134
		SPHome_SharepointHome_HomePageCache,
		// Token: 0x0400B437 RID: 46135
		SPHome_SharepointHome_HomePageContext,
		// Token: 0x0400B438 RID: 46136
		SPOTenantAdmin_AggregatedStore_CreateSPList,
		// Token: 0x0400B439 RID: 46137
		SPOTenantAdmin_AggregatedStore_DeleteSiteCollection,
		// Token: 0x0400B43A RID: 46138
		SPOTenantAdmin_AggregatedStore_EnsureAdminSiteUnlock,
		// Token: 0x0400B43B RID: 46139
		SPOTenantAdmin_AggregatedStore_MarkSiteCollectionIngStatus,
		// Token: 0x0400B43C RID: 46140
		SPOTenantAdmin_AggregatedStore_TryEnsureStore,
		// Token: 0x0400B43D RID: 46141
		SPOTenantAdmin_AggregatedStore_TryEnsureStoreWithRetry,
		// Token: 0x0400B43E RID: 46142
		SPOTenantAdmin_AggregatedStore_UpdateSiteCollection,
		// Token: 0x0400B43F RID: 46143
		SPOTenantAdmin_RestAPI_EmailAdmins,
		// Token: 0x0400B440 RID: 46144
		SPOTenantAdmin_RestAPI_EmailAdminsPushNotification,
		// Token: 0x0400B441 RID: 46145
		SPOTenantAdmin_RestAPI_ExportCSVFile,
		// Token: 0x0400B442 RID: 46146
		SPOTenantAdmin_RestAPI_GetSiteLockStateById,
		// Token: 0x0400B443 RID: 46147
		SPOTenantAdmin_RestAPI_GetSitePropertiesById,
		// Token: 0x0400B444 RID: 46148
		SPOTenantAdmin_RestAPI_SettingsServiceUpdate,
		// Token: 0x0400B445 RID: 46149
		SPOTenantAdmin_SocialBar_SocialBarOnSitePagesDisabled,
		// Token: 0x0400B446 RID: 46150
		SPOTenantAdmin_SocialBar_SocialBarOnSitePagesDisabledSet,
		// Token: 0x0400B447 RID: 46151
		SPOTenantAdmin_SPListUpgrader_RemoveBOTSites,
		// Token: 0x0400B448 RID: 46152
		SPOTenantAdmin_SPListUpgrader_ResetIncorrectSiteStates,
		// Token: 0x0400B449 RID: 46153
		SPOTenantAdmin_SPOTenantAdminSPListUtilities_CreateTenantAdminSPListViewsWithRetry,
		// Token: 0x0400B44A RID: 46154
		SPOTenantAdmin_SPTenantAdminSiteCollection_TextFieldUpdate,
		// Token: 0x0400B44B RID: 46155
		SPOTenantAdmin_SPTenantAdminSiteCollection_TryMarkIngStatus,
		// Token: 0x0400B44C RID: 46156
		SPOTenantAdmin_SPTenantAdminUtilities_IsValidTenant,
		// Token: 0x0400B44D RID: 46157
		SPOTenantAdmin_SyncSite_ClassicSiteRemove,
		// Token: 0x0400B44E RID: 46158
		SPOTenantAdmnn_SyncSite_ClassicSiteRemoveDeleted,
		// Token: 0x0400B44F RID: 46159
		SPOTenantAdmin_SyncSite_ClassicSiteRename,
		// Token: 0x0400B450 RID: 46160
		SPOTenantAdmin_SyncSite_ClassicSiteUpdate,
		// Token: 0x0400B451 RID: 46161
		SPOTenantAdmin_SyncSite_ClassicSiteUpdateMarkIng,
		// Token: 0x0400B452 RID: 46162
		SPOTenantAdmin_SyncSite_ModernSiteCreate,
		// Token: 0x0400B453 RID: 46163
		SPOTenantAdmin_SyncSite_ModernSitePropertyUpdate,
		// Token: 0x0400B454 RID: 46164
		SPOTenantAdmin_SyncSite_ModernSiteRemove,
		// Token: 0x0400B455 RID: 46165
		SPOTenantAdmin_SyncSite_ModernSiteRemoveDeleted,
		// Token: 0x0400B456 RID: 46166
		SPOTenantAdmin_SyncSite_ModernSiteRestoreDeleted,
		// Token: 0x0400B457 RID: 46167
		SPOTenantAdmin_TimerJob_ChangeLogSync,
		// Token: 0x0400B458 RID: 46168
		SPOTenantAdmin_TimerJob_ChangeLogSyncLastRunTimeSpan,
		// Token: 0x0400B459 RID: 46169
		SPOTenantAdmin_TimerJob_ChangeLogSyncDBLastProcessTime,
		// Token: 0x0400B45A RID: 46170
		SPOTenantAdmin_TimerJob_ChangeLogSyncStartTokenFreshness,
		// Token: 0x0400B45B RID: 46171
		SPOTenantAdmin_TimerJob_ChangeLogSyncValidSPChange,
		// Token: 0x0400B45C RID: 46172
		SPOTenantAdmin_TimerJob_ChangeLogSyncValidSPSiteChange,
		// Token: 0x0400B45D RID: 46173
		SPOTenantAdmin_TimerJob_FullSync,
		// Token: 0x0400B45E RID: 46174
		SPOTenantAdmin_TimerJob_FullSyncScanDuration,
		// Token: 0x0400B45F RID: 46175
		SPOTenantAdmin_TimerJob_MiniFullSync,
		// Token: 0x0400B460 RID: 46176
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_GetDataFromGraphAPI,
		// Token: 0x0400B461 RID: 46177
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_CFRDataItemsCount,
		// Token: 0x0400B462 RID: 46178
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_CFRDataRequestCount,
		// Token: 0x0400B463 RID: 46179
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_IngestWork,
		// Token: 0x0400B464 RID: 46180
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_ProcessWorkItems,
		// Token: 0x0400B465 RID: 46181
		SPOTenantAdmin_UpdateO365ProvidedSPSiteActivityDataJob_UpdateSPList,
		// Token: 0x0400B466 RID: 46182
		SPOTenantAdmin_V1_AppsOnLoad,
		// Token: 0x0400B467 RID: 46183
		SPOTenantAdmin_V1_BcsOnLoad,
		// Token: 0x0400B468 RID: 46184
		SPOTenantAdmin_V1_ConfigureHybridOnLoad,
		// Token: 0x0400B469 RID: 46185
		SPOTenantAdmin_V1_DeviceAccessOnLoad,
		// Token: 0x0400B46A RID: 46186
		SPOTenantAdmin_V1_InfoPathOnLoad,
		// Token: 0x0400B46B RID: 46187
		SPOTenantAdmin_V1_RecordsManagementOnLoad,
		// Token: 0x0400B46C RID: 46188
		SPOTenantAdmin_V1_SearchOnLoad,
		// Token: 0x0400B46D RID: 46189
		SPOTenantAdmin_V1_SecureStoreOnLoad,
		// Token: 0x0400B46E RID: 46190
		SPOTenantAdmin_V1_SettingsOnLoad,
		// Token: 0x0400B46F RID: 46191
		SPOTenantAdmin_V1_SettingsUsage,
		// Token: 0x0400B470 RID: 46192
		SPOTenantAdmin_V1_SharingOnLoad,
		// Token: 0x0400B471 RID: 46193
		SPOTenantAdmin_V1_SiteCollectionsOnLoad,
		// Token: 0x0400B472 RID: 46194
		SPOTenantAdmin_V1_TermStoreOnLoad,
		// Token: 0x0400B473 RID: 46195
		SPOTenantAdmin_V1_UserProfilesOnLoad,
		// Token: 0x0400B474 RID: 46196
		SPTimerJob_FilePostProcessing,
		// Token: 0x0400B475 RID: 46197
		SPReliability_WriteCil,
		// Token: 0x0400B476 RID: 46198
		STS_SPMR_MixedReality,
		// Token: 0x0400B477 RID: 46199
		STS_RestAPI_SPSite_GetUrlById,
		// Token: 0x0400B478 RID: 46200
		STS_Site_UpdateQuota,
		// Token: 0x0400B479 RID: 46201
		STS_SPList_GetListDataAsStream,
		// Token: 0x0400B47A RID: 46202
		STS_SPSite_Create,
		// Token: 0x0400B47B RID: 46203
		STS_SPSite_Delete,
		// Token: 0x0400B47C RID: 46204
		STS_SPSite_DefaultSPGroupsAsyncFeatureActivation,
		// Token: 0x0400B47D RID: 46205
		STS_SPSite_DefaultSPGroupsSiteMasterFeatureActivation,
		// Token: 0x0400B47E RID: 46206
		STS_SPWeb_DefaultDocumentLibraryUrl,
		// Token: 0x0400B47F RID: 46207
		STS_SPWeb_GetDocumentLibraries,
		// Token: 0x0400B480 RID: 46208
		STS_WebTemplateExtensions_AddView,
		// Token: 0x0400B481 RID: 46209
		STS_WebTemplateExtensions_CreateContentTypeAddColumn,
		// Token: 0x0400B482 RID: 46210
		STS_WebTemplateExtensions_CreateContentTypeCreate,
		// Token: 0x0400B483 RID: 46211
		STS_WebTemplateExtensions_CreateContentTypeExecute,
		// Token: 0x0400B484 RID: 46212
		STS_WebTemplateExtensions_CreateContentTypeRemoveColumn,
		// Token: 0x0400B485 RID: 46213
		STS_WebTemplateExtensions_CreateSiteColumn,
		// Token: 0x0400B486 RID: 46214
		STS_WebTemplateExtensions_InstallSPFXSolution,
		// Token: 0x0400B487 RID: 46215
		STS_WebTemplateExtensions_JoinHubSite,
		// Token: 0x0400B488 RID: 46216
		STS_WebTemplateExtensions_LeftNavAdd,
		// Token: 0x0400B489 RID: 46217
		STS_WebTemplateExtensions_RemoveView,
		// Token: 0x0400B48A RID: 46218
		STS_WebTemplateExtensions_SetRegionalSettings,
		// Token: 0x0400B48B RID: 46219
		STS_WebTemplateExtensions_SetSiteExternalSharingCapability,
		// Token: 0x0400B48C RID: 46220
		STS_WebTemplateExtensions_SiteLogoSet,
		// Token: 0x0400B48D RID: 46221
		SubscriptionSettings_FundamentalSiteMissing,
		// Token: 0x0400B48E RID: 46222
		SubscriptionSettings_IsReadOnlyModeDueToFallBack,
		// Token: 0x0400B48F RID: 46223
		SubscriptionSettings_IsReadOnlyModeDueToFallBack_Exception,
		// Token: 0x0400B490 RID: 46224
		SubscriptionSettings_IsReadOnlyModeDueToFallBack_RemoveObject,
		// Token: 0x0400B491 RID: 46225
		SubscriptionSettings_IsReadOnlyModeDueToFallBack_StoreObject,
		// Token: 0x0400B492 RID: 46226
		SubscriptionSettings_Proxy_FeaturePack_DeleteMapping,
		// Token: 0x0400B493 RID: 46227
		SubscriptionSettings_Proxy_FeaturePack_DeletePropertySet,
		// Token: 0x0400B494 RID: 46228
		SubscriptionSettings_Proxy_FeaturePack_GetAllFeaturePacks,
		// Token: 0x0400B495 RID: 46229
		SubscriptionSettings_Proxy_FeaturePack_GetPropertySet,
		// Token: 0x0400B496 RID: 46230
		SubscriptionSettings_Proxy_FeaturePack_GetPropertySetIds,
		// Token: 0x0400B497 RID: 46231
		SubscriptionSettings_Proxy_FeaturePack_GetSubscriptionPropertySet,
		// Token: 0x0400B498 RID: 46232
		SubscriptionSettings_Proxy_FeaturePack_SetMapping,
		// Token: 0x0400B499 RID: 46233
		SubscriptionSettings_Proxy_FeaturePack_SetPropertySet,
		// Token: 0x0400B49A RID: 46234
		SubscriptionSettings_Proxy_LogUnexpectedCall,
		// Token: 0x0400B49B RID: 46235
		SubscriptionSettings_Proxy_NotDualWrite_DeletePropertySet,
		// Token: 0x0400B49C RID: 46236
		SubscriptionSettings_Proxy_NotDualWrite_DeleteSubscriptionMetadata,
		// Token: 0x0400B49D RID: 46237
		SubscriptionSettings_Proxy_NotDualWrite_GetSubscriptionMetadata,
		// Token: 0x0400B49E RID: 46238
		SubscriptionSettings_Proxy_NotDualWrite_GetSubscriptionPropertySet,
		// Token: 0x0400B49F RID: 46239
		SubscriptionSettings_Proxy_NotDualWrite_PutSubscriptionMetadata,
		// Token: 0x0400B4A0 RID: 46240
		SubscriptionSettings_Proxy_NotDualWrite_SetPropertySet,
		// Token: 0x0400B4A1 RID: 46241
		SubscriptionSettings_Proxy_NotDualWrite_SetSubscriptionPropertySet,
		// Token: 0x0400B4A2 RID: 46242
		SubscriptionSettings_ServiceDataDsnMissing,
		// Token: 0x0400B4A3 RID: 46243
		SyncToAD_Application_WriteCookie,
		// Token: 0x0400B4A4 RID: 46244
		TenantProvision_Provision_EventHandled,
		// Token: 0x0400B4A5 RID: 46245
		TenantProvision_Provision_Provisioning,
		// Token: 0x0400B4A6 RID: 46246
		TenantProvision_Provision_SIMove,
		// Token: 0x0400B4A7 RID: 46247
		TenantWorkflow_WorkItem_AssignedWorkItem1,
		// Token: 0x0400B4A8 RID: 46248
		TenantWorkflow_WorkItem_AssignedWorkItem2,
		// Token: 0x0400B4A9 RID: 46249
		TenantWorkflow_WorkItem_AssignedWorkItem3,
		// Token: 0x0400B4AA RID: 46250
		TenantWorkflow_WorkItem_CheckIsAssignedWorkItem,
		// Token: 0x0400B4AB RID: 46251
		TenantWorkflow_WorkItem_Completed,
		// Token: 0x0400B4AC RID: 46252
		TenantWorkflow_WorkItem_ContentDatabaseCannotProcess,
		// Token: 0x0400B4AD RID: 46253
		TenantWorkflow_WorkItem_CorruptedState,
		// Token: 0x0400B4AE RID: 46254
		TenantWorkflow_WorkItem_CreateTenant,
		// Token: 0x0400B4AF RID: 46255
		TenantWorkflow_WorkItem_EmptySPWorkItems,
		// Token: 0x0400B4B0 RID: 46256
		TenantWorkflow_WorkItem_ExecuteWorkflowJob,
		// Token: 0x0400B4B1 RID: 46257
		TenantWorkflow_WorkItem_FoundSameSiteWorkItem,
		// Token: 0x0400B4B2 RID: 46258
		TenantWorkflow_WorkItem_NewSPOSiteCollectionTaskCoreExecute,
		// Token: 0x0400B4B3 RID: 46259
		TenantWorkflow_WorkItem_NotFoundWorkItem,
		// Token: 0x0400B4B4 RID: 46260
		TenantWorkflow_WorkItem_NotSafeWorkItem,
		// Token: 0x0400B4B5 RID: 46261
		TenantWorkflow_WorkItem_ProcessWorkItem,
		// Token: 0x0400B4B6 RID: 46262
		TenantWorkflow_WorkItem_ProvisionUserGroupsToWeb,
		// Token: 0x0400B4B7 RID: 46263
		TenantWorkflow_WorkItem_ProvisionUsersToLiteSite,
		// Token: 0x0400B4B8 RID: 46264
		TenantWorkflow_WorkItem_RegisterTenantProfileExtension,
		// Token: 0x0400B4B9 RID: 46265
		TenantWorkflow_WorkItem_SendMessageCenterNotification,
		// Token: 0x0400B4BA RID: 46266
		TenantWorkflow_WorkItem_SetBPOSLiteSiteTitle,
		// Token: 0x0400B4BB RID: 46267
		TenantWorkflow_WorkItem_SiteMoveAbort,
		// Token: 0x0400B4BC RID: 46268
		TenantWorkflow_WorkItem_SiteMoveExtend,
		// Token: 0x0400B4BD RID: 46269
		TenantWorkflow_WorkItem_UpgradeTenantAdminIfRequired,
		// Token: 0x0400B4BE RID: 46270
		TenantWorkflow_WorkItem_WorkflowJobStop,
		// Token: 0x0400B4BF RID: 46271
		TenantWorkflow_WorkItem_WorkItemDeletionFailed,
		// Token: 0x0400B4C0 RID: 46272
		TenantWorkflow_WorkItem_WorkItemExecutionInMin,
		// Token: 0x0400B4C1 RID: 46273
		TenantWorkflow_WorkItem_WorkItemUpdateFailed,
		// Token: 0x0400B4C2 RID: 46274
		TenantWorkflow_WorkItem_WorkItemWithEmptyProcessingId,
		// Token: 0x0400B4C3 RID: 46275
		TenantWorkflow_WorkItem_StaleWorkItems1,
		// Token: 0x0400B4C4 RID: 46276
		TenantWorkflow_WorkItem_StaleWorkItems2,
		// Token: 0x0400B4C5 RID: 46277
		TenantWorkflow_WorkItem_StaleWorkItems3,
		// Token: 0x0400B4C6 RID: 46278
		TenantWorkflow_WorkItem_StaleWorkItems4,
		// Token: 0x0400B4C7 RID: 46279
		TimerService_TimerJobDatabasePartitioningForAllWebApps,
		// Token: 0x0400B4C8 RID: 46280
		TimerService_TimerJobDatabasePartitioningPerWebApp,
		// Token: 0x0400B4C9 RID: 46281
		TimerService_HealthCheck_TimerJob,
		// Token: 0x0400B4CA RID: 46282
		UnifiedApp_Doc2OnDeferredRender,
		// Token: 0x0400B4CB RID: 46283
		UnifiedApp_Doc2OnInit,
		// Token: 0x0400B4CC RID: 46284
		UnifiedApp_Doc2OnLoad,
		// Token: 0x0400B4CD RID: 46285
		UnifiedApp_Doc2OnLoadCreateNew,
		// Token: 0x0400B4CE RID: 46286
		UnifiedApp_Doc2OnPreRender,
		// Token: 0x0400B4CF RID: 46287
		UnifiedApp_OnDeferredRender,
		// Token: 0x0400B4D0 RID: 46288
		UnifiedApp_OnInit,
		// Token: 0x0400B4D1 RID: 46289
		UnifiedApp_OnLoad,
		// Token: 0x0400B4D2 RID: 46290
		UnifiedApp_OnLoadCreateNew,
		// Token: 0x0400B4D3 RID: 46291
		UnifiedApp_OnPreRender,
		// Token: 0x0400B4D4 RID: 46292
		UserProfileApplication_AttributeSync_BulkUpdateUserPDL,
		// Token: 0x0400B4D5 RID: 46293
		UserProfileApplication_AttributeSync_ProcessImportOU,
		// Token: 0x0400B4D6 RID: 46294
		UserProfileApplication_AttributeSync_SyncFromSPODS,
		// Token: 0x0400B4D7 RID: 46295
		UserProfileApplication_AttributeSync_UpdateSyncStatus,
		// Token: 0x0400B4D8 RID: 46296
		UserProfileApplication_DumpInfo_UserTenantInstanceInBatch,
		// Token: 0x0400B4D9 RID: 46297
		UserProfileApplication_DumpInfo_UserTenantInstance,
		// Token: 0x0400B4DA RID: 46298
		UserProfileApplication_FreshnessReport_ADImport,
		// Token: 0x0400B4DB RID: 46299
		UserProvision_Provision_CrossGeoUser,
		// Token: 0x0400B4DC RID: 46300
		UserProvision_Provision_CrossGeoUserPlacement,
		// Token: 0x0400B4DD RID: 46301
		UserProvision_Provision_CrossGeoUserPlacementFail,
		// Token: 0x0400B4DE RID: 46302
		UserProvision_Provision_CrossGeoUserPlacementLatencyInSec,
		// Token: 0x0400B4DF RID: 46303
		UserProvision_Provision_CrossGeoUserPlacementWorkItem,
		// Token: 0x0400B4E0 RID: 46304
		UserProvision_Provision_HandlePdlAndServiceInfo,
		// Token: 0x0400B4E1 RID: 46305
		UserProvision_Provision_HandleLocalMncUserPdlNotMatch,
		// Token: 0x0400B4E2 RID: 46306
		UserProvision_Provision_Provisioning,
		// Token: 0x0400B4E3 RID: 46307
		UserProvision_Provision_ReassignServiceInfo,
		// Token: 0x0400B4E4 RID: 46308
		UserProvision_Provision_ListDurationInMilliSec,
		// Token: 0x0400B4E5 RID: 46309
		UserProvision_Provision_WorkItemDurationInMilliSec,
		// Token: 0x0400B4E6 RID: 46310
		VroomFSV2_Drive_Activities,
		// Token: 0x0400B4E7 RID: 46311
		VroomFSV2_Drive_ActivityCounts,
		// Token: 0x0400B4E8 RID: 46312
		VroomFSV2_FileSystemItem_Activities,
		// Token: 0x0400B4E9 RID: 46313
		VroomFSV2_FileSystemItem_FolderActivities,
		// Token: 0x0400B4EA RID: 46314
		VroomFSV2_List_Activities,
		// Token: 0x0400B4EB RID: 46315
		VroomFSV2_ListItem_Activities,
		// Token: 0x0400B4EC RID: 46316
		VroomFSV2_SharedWithMe,
		// Token: 0x0400B4ED RID: 46317
		VroomFSV2_Substrate_Default,
		// Token: 0x0400B4EE RID: 46318
		VroomFSV2_Substrate_OfficeGraphInsights,
		// Token: 0x0400B4EF RID: 46319
		Watchtower_PathValidation_Udp53,
		// Token: 0x0400B4F0 RID: 46320
		Watchtower_PathValidation_Tcp25,
		// Token: 0x0400B4F1 RID: 46321
		Watchtower_PathValidation_Tcp53,
		// Token: 0x0400B4F2 RID: 46322
		Watchtower_PathValidation_Tcp80,
		// Token: 0x0400B4F3 RID: 46323
		Watchtower_PathValidation_Tcp83,
		// Token: 0x0400B4F4 RID: 46324
		Watchtower_PathValidation_Tcp84,
		// Token: 0x0400B4F5 RID: 46325
		Watchtower_PathValidation_Tcp123,
		// Token: 0x0400B4F6 RID: 46326
		Watchtower_PathValidation_Tcp135,
		// Token: 0x0400B4F7 RID: 46327
		Watchtower_PathValidation_Tcp443,
		// Token: 0x0400B4F8 RID: 46328
		Watchtower_PathValidation_Tcp444,
		// Token: 0x0400B4F9 RID: 46329
		Watchtower_PathValidation_Tcp445,
		// Token: 0x0400B4FA RID: 46330
		Watchtower_PathValidation_Tcp454,
		// Token: 0x0400B4FB RID: 46331
		Watchtower_PathValidation_Tcp572,
		// Token: 0x0400B4FC RID: 46332
		Watchtower_PathValidation_Tcp1433,
		// Token: 0x0400B4FD RID: 46333
		Watchtower_PathValidation_Tcp1434,
		// Token: 0x0400B4FE RID: 46334
		Watchtower_PathValidation_Tcp5723,
		// Token: 0x0400B4FF RID: 46335
		Watchtower_PathValidation_Tcp5724,
		// Token: 0x0400B500 RID: 46336
		Watchtower_PathValidation_Tcp8172,
		// Token: 0x0400B501 RID: 46337
		Watchtower_PathValidation_Tcp8443,
		// Token: 0x0400B502 RID: 46338
		Watchtower_PathValidation_Tcp11000,
		// Token: 0x0400B503 RID: 46339
		Watchtower_PathValidation_TcpGeneric,
		// Token: 0x0400B504 RID: 46340
		Watchtower_PathValidation_UdpGeneric,
		// Token: 0x0400B505 RID: 46341
		Watchtower_PathValidation_Generic,
		// Token: 0x0400B506 RID: 46342
		WopiHandler_CheckFile,
		// Token: 0x0400B507 RID: 46343
		WopiHandler_CheckFolder,
		// Token: 0x0400B508 RID: 46344
		WopiHandler_GetFile,
		// Token: 0x0400B509 RID: 46345
		WopiHandler_GetMoreInfo,
		// Token: 0x0400B50A RID: 46346
		WopiHandler_InitAndValidateFile,
		// Token: 0x0400B50B RID: 46347
		WopiHandler_InitAndValidateFolder,
		// Token: 0x0400B50C RID: 46348
		WopiHandler_PutFile,
		// Token: 0x0400B50D RID: 46349
		WopiHandler_PutRelativeFile,
		// Token: 0x0400B50E RID: 46350
		WopiHandler_RenameFile,
		// Token: 0x0400B50F RID: 46351
		WopiHandler_RunCobalt
	}
}
