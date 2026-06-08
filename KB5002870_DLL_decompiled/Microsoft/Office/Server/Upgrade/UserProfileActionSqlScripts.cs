namespace Microsoft.Office.Server.Upgrade;

internal static class UserProfileActionSqlScripts
{
	internal static string ADImportAttributes;

	internal static string ADImportConstantPropertyMappingUpgradeAction;

	internal static string ADImportDCMappingIndexUpgradeAction;

	internal static string ADImportFailedItemDetails;

	internal static string ADImportFailedItemDetailsExecutePermissions;

	internal static string ADImportPropertyMappingUpgradeAction;

	internal static string ADImportTimeDiagnostics;

	internal static string ADImportUpgradeAction;

	internal static string AddADImportAttributeSyncStatus;

	internal static string AddActivityFeedIndexes;

	internal static string AddCollaborationSpaceTableType;

	internal static string AddCollaborationSpaces;

	internal static string AddConfigPropertyValues;

	internal static string AddDirectoryObjectQueue;

	internal static string AddIsImportedBitToDNLookup;

	internal static string AddMappedAttributeToBusinessDataCatalogConnections;

	internal static string AddMemberGroupDefaultTypeIndex;

	internal static string AddMemberGroupFilteredIndex;

	internal static string AddMissingObjectIDPropertyValue;

	internal static string AddNeedsFullImport;

	internal static string AddNoMembershipNonRecursiveSelfParentsCheck;

	internal static string AddNoMembershipRecursiveSelfParentsCheck;

	internal static string AddNotebookUrlToUnifiedGroups;

	internal static string AddO15DefaultFirstRunProfileValue;

	internal static string AddPropertyIdsTableType;

	internal static string AddSecondaryMySiteAdmin;

	internal static string AddUnifiedGroupSchema;

	internal static string AddUpnsTableType;

	internal static string AddUserProfileDeleteScheduleSchema;

	internal static string AddUserProfileEventLogIndex;

	internal static string AddWSSSyncTables;

	internal static string AddtvpUserPropertyValues;

	internal static string BlogDiscussionNotifications;

	internal static string BlogPostPrivacyProperty;

	internal static string ChangeUserMembershipsClusteringKey;

	internal static string ChangeUserProfile_FullbDeletedIndex;

	internal static string CommunityNotifications;

	internal static string ConvertNtextColumnsToNvarchar;

	internal static string CreateDirectoryObjectEventLogTables;

	internal static string CreateEventLogIndex;

	internal static string CreateNewPostDefinitionsForO14ActivityEvents;

	internal static string CreateTenantIndexOnOU;

	internal static string DefineObjectIdsType;

	internal static string DefinePDLsType;

	internal static string DeletePersistToCacheBitMaskForRefLikePostDefinition;

	internal static string DeprecatedTablesCleanUp;

	internal static string DirectoryObjectEventLogTimerJob;

	internal static string DirectoryObjectQueueIdentity;

	internal static string DiscussionReplyNotifications;

	internal static string DropAndCreateMicrofeedPostDefinitions;

	internal static string EduDefinitions;

	internal static string EnableTenantReadOnlySupportTriggers;

	internal static string FebCUSyncRelated;

	internal static string FilterOutUnlicensed;

	internal static string FixContacts;

	internal static string FixDirectoryObjectQueueValuesPrimaryKey;

	internal static string FixFillFactors;

	internal static string FixMySiteDeletionStatusCreatedIndex;

	internal static string FixUpCasingIssueInReportChainPK;

	internal static string HomePhoneCellPhoneDefaultPrivacy;

	internal static string ImportDCMappiingSyncTimesUpgrader;

	internal static string ImportDCMappingSSLAndFilterUpgrader;

	internal static string ImportExportPostProcessingPerformanceImprovement;

	internal static string ImproveADImportPerformance;

	internal static string ImproveEnumProfileRecordsPerformance;

	internal static string IsVisibleOffForDNProperties;

	internal static string LangPacksAppliedUpgrader;

	internal static string LanguageAndRegionSectionMerge;

	internal static string LeadersTable;

	internal static string MakeMSOnlineObjectIDSearchable;

	internal static string MakeManagerPropertySearchable;

	internal static string MakeSpsSipAddressPropertySearchable;

	internal static string MembershipDeltaProcessing;

	internal static string MoveRegionalPropertyDisplayOrder;

	internal static string MoveToUpaSchema;

	internal static string NormalizeSchemaForUpgrade;

	internal static string PartitionIDConstraintForBDCAndAllWebSyncTables;

	internal static string ProfileCapabilitiesPropertyReplicationUpgrader;

	internal static string ProfileDBSearchTermStats;

	internal static string ProfileFeedPropertyReplicationUpgrader;

	internal static string ProfilePolicyPeopleSettingsPeopleOnMySiteUpgrader;

	internal static string ProfilePrivacyProperties;

	internal static string ProfilePropertyRegionalSettingsInitializedUpgrader;

	internal static string PropertyValueLookup;

	internal static string RegionalSettingsInitializedFix;

	internal static string RemoveGetAliasListAndRunAllOrgleRules;

	internal static string RemoveProfileLastUpdateTime;

	internal static string RemoveProfileStatsHandleDeletes;

	internal static string RemoveReportChain_Temp;

	internal static string RemoveSPSRefreshTokenProperty;

	internal static string RemoveUnusedIndexesFromUPEL;

	internal static string RemoveUnusedTables;

	internal static string RemoveUserMembershipsExpandedRows;

	internal static string RemoveUserProfileFullDocID;

	internal static string RemoveWSSSyncTables;

	internal static string ReorganizeDNLookup;

	internal static string ReplaceEmptyGroupTitleStrings;

	internal const string RevokeRolesPermissionsForProfileDatabase = "\r\n            IF  EXISTS (SELECT TOP 1 1 FROM sys.database_principals WHERE name = N'SPDataAccess' AND type = 'R')\r\n            BEGIN\r\n                DECLARE @objname sysname, @objtype NVARCHAR(max), @datatype NVARCHAR(max), @query NVARCHAR(max)\r\n                -- Revoke INSERT, DELETE, UPDATE, ALTER on all SharePoint tables\r\n                DECLARE c CURSOR LOCAL FAST_FORWARD FOR\r\n                    SELECT TABLE_NAME\r\n                    FROM INFORMATION_SCHEMA.TABLES\r\n                    WHERE TABLE_SCHEMA = 'DBO'\r\n                    AND TABLE_TYPE='BASE TABLE'\r\n\r\n                OPEN c\r\n                WHILE 1 = 1\r\n                BEGIN\r\n                    FETCH NEXT FROM c INTO @objname\r\n                    IF @@FETCH_STATUS = -1\r\n                        BREAK\r\n                    IF @@FETCH_STATUS = 0\r\n                    BEGIN\r\n                        SET @query = 'REVOKE INSERT, DELETE, UPDATE, ALTER ON [dbo].' + quotename(@objname) + ' FROM [SPDataAccess]'\r\n\r\n                        EXEC sp_executesql @query\r\n                    END\r\n                END\r\n                CLOSE c\r\n                DEALLOCATE c\r\n\r\n                -- Revoke create table permission\r\n                REVOKE CREATE TABLE FROM [SPDataAccess]\r\n\r\n                -- Revoke alter on schema dbo\r\n                Revoke ALTER ON SCHEMA::DBO From [SPDataAccess]\r\n            END\r\n        ";

	internal static string RevokeRolesPermissionsForSocialDatabase;

	internal static string SecondaryMySiteOwnerUpgrader;

	internal const string SetAutoUpdateAsync_Drop = "\r\nIF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[proc_UpdateStatistics]') AND type in (N'P', N'PC'))\r\nDROP PROCEDURE [dbo].[proc_UpdateStatistics]\r\nGO\r\n\r\nIF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[proc_UpdateStatisticsInternal]') AND type in (N'P', N'PC'))\r\nDROP PROCEDURE [dbo].[proc_UpdateStatisticsInternal]\r\nGO\r\n";

	internal const string SetAutoUpdateAsync_Stats = "\r\nIF SERVERPROPERTY('EngineEdition') <> 5\r\nBEGIN\r\n    -- SQL Azure doesnt support turning off statistics\r\n    DECLARE @cmd nvarchar(max)\r\n    SET @cmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS OFF, AUTO_UPDATE_STATISTICS ON, AUTO_UPDATE_STATISTICS_ASYNC ON WITH ROLLBACK IMMEDIATE'\r\n    EXEC (@cmd)\r\nEND\r\n";

	internal static string SetNonSystemOOBPropertiesToBeSystem;

	internal static string TaskListNewsFeedDefinitions;

	internal static string TenantProvisioningPerformanceImprovement;

	internal static string TenantReadOnlySupport;

	internal static string TenantStagedDataRemovalSupport;

	internal static string TenantsAccessDelegationOnMySiteCleanupEnabledUpgrader;

	internal static string TenantsMigrateO14ActivitiesEnabledUpgrader;

	internal static string TenantsMySiteMicroblogEMailsEnabledUpgrader;

	internal static string TenantsMySitesPublicEnabledUpgrader;

	internal static string TenantsNewsFeedEnabledDefaultUpgrader;

	internal static string TenantsNewsFeedEnabledUpgrader;

	internal static string TenantsSocialSecurityTrimmerSettingsUpgrader;

	internal static string UndeleteSynchronizedUsers;

	internal static string UnifiedGroupContentDbJob;

	internal static string UnifiedGroupSoftDeleteSupport;

	internal static string UnifiedGroupTargetTenantInstanceIdSupport;

	internal static string UnifiedGroupTenantInstanceIdSupport;

	internal static string UpdateIsSystemAttributeForOOBProperties;

	internal static string UpdateRegionalAndLanguageSettingsProperties;

	internal static string UpdateSharedListSyncProperties;

	internal static string UpdateSyncCookieSizeForADImportDCMappingUpgradeAction;

	internal static string UpgradeFromOffice14SU2;

	internal static string UserChangesImport;

	internal static string UserProfileMultiGeoSyncFailedItems;

	internal static string UserProfileMultiGeoSyncState;

	internal static string VideoUserPopupRemovalScript;

	internal static string AddDelveFlags
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddMsOnlineObjectIdProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddMultiGeoFlagsProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddOfficeGraphPrivacySettings
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddOfficeGraphUserExperiencePropertyHideFromAddressLists
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddOfficeGraphUserExperiencePropertyRecipientTypeDetails
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddOfficeGraphUserExperiencePropertyUserType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddPointPublishingUrlProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddPulseMRUPeople
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddRefreshTokenProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddSPSPictureProperties
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddSharePointHomeExperienceStateProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddTenantInstanceIdProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddUserProfilePropertyPreferredDataLocation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string AddVideoPopupUserDialogSettings
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string HashTagsInitialization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string NewSeachTermSetsMappingUpgrader
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string O15FirstRunExperienceInitialization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PersonalSiteCapabilitiesInitialization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PersonalSiteInstantiationStateInitialization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string PersonalSiteMonitoringEnhancementsInitialization
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string ProfileFeedPropertiesUpgrader
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string ProfilePropertiesUpgrader
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string RegionalSettingsAndLanguageSettings
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string UpdateHashTagsTermSetBound
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string UserPrincipalNameUpgrader
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}
}
