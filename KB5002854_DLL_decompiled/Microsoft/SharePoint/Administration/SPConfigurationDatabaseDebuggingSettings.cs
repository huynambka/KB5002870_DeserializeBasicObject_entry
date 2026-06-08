using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPConfigurationDatabaseDebuggingSettings
{
	private static SPVolatileCache<string, bool> s_FileTests = null;

	private static readonly Guid s_SPEED_ConfigDB_preloadConfigCacheKillSwitch = new Guid("5790d101-8346-4e9c-a947-9b0bee56e191");

	private static readonly Guid s_SPEED_ConfigDB_useDerivedCollectionCacheRefreshKillSwitch = new Guid("047d228f-4b60-4734-ae15-6cfb23559a26");

	private static readonly Guid s_SPEED_ConfigDB_trustDerivedCollectionCacheRefreshKillSwitch = new Guid("352c8455-84ca-46a8-ae05-606151b4be01");

	private static readonly Guid s_SPEED_ConfigDB_validateDerivedCollectionCacheQueryKillSwitch = new Guid("31a557a5-c6be-4da3-a2a5-ea9fe3b1f3b0");

	private static readonly Guid s_SPEED_ConfigDB_validateDerivedCollectionCacheUpdateKillSwitch = new Guid("da681c03-16d0-47a1-888b-4a140d8f70d2");

	private static readonly Guid s_SPEED_ConfigDB_serializeCollectionCacheRefreshKillSwitch = new Guid("e2e0087d-bd80-4725-981e-8e0a3bc46d29");

	private static readonly Guid s_SPEED_ConfigDB_minimalDependentObjectRefreshKillSwitch = new Guid("fa5ef393-9384-467f-bd70-eaf0b59dea9b");

	private static readonly Guid s_SPEED_ConfigDB_dirtyAllCollectionsOnChangeKillSwitch = new Guid("2eafd664-9eb3-4ab3-b503-29162f3f8039");

	private static readonly Guid s_SPEED_ConfigDB_treatMissingConfigObjectInWatcherAsDelete = new Guid("2e16f58c-700d-4e9a-b33d-6c0bf788d097");

	private static readonly Guid s_SPEED_ConfigDB_trustDerivedCollectionCacheForDeletedObjectFetch = new Guid("70f420cc-bf2d-4470-826e-3cb920d49543");

	private static readonly Guid s_SPEED_ConfigDB_useSPServerDeleteFileOrDirectoryForCacheFlush = new Guid("e824cda4-922b-4cec-823f-7fe9a60c8d21");

	private static readonly Guid s_SPEED_ConfigDB_skipSetFailureFlagInTimerRefreshKillSwitch = new Guid("8F882A59-2D5E-4E2F-95B0-0216A4A494EF");

	private static readonly Guid s_SPEED_ConfigDB_validateAndRefreshDerivedCollectionCacheKillSwitch = new Guid("8CD796F9-662D-4753-93D8-7204DD958337");

	private static readonly Guid s_SPEED_ConfigDB_fullRefreshDerivedCollectionCacheKillSwitch = new Guid("BB4C90E0-5AB7-4C4C-AD2E-B7E2B633D541");

	private static readonly Guid s_SPEED_ConfigDB_useCacheFileReplaceInsteadOfCopyKillSwitch = new Guid("d319e2bf-c3f7-44e4-935a-940aa2047371");

	private static readonly Guid s_SPEED_ConfigDB_deleteUnknownObjectCacheFilesInCollectionCacheRefreshKillSwitch = new Guid("6E8C10F0-5081-48DB-9691-7449FE44EF0D");

	private static readonly Guid s_ConfigDB_useHashtableInsteadOfBinarySearchCode = new Guid("DFADC43D-B6D9-4482-9FCB-FDF5E55D726D");

	private static readonly Guid s_SPEED_ConfigDB_useConfigCacheDuringUpgradeSPFarmKillSwitch = new Guid("F21925A7-640D-49EF-AE2F-1973EB956C8C");

	private static readonly Guid s_SPEED_ConfigDB_useRefreshCacheFlagsInSprocKillSwitch = new Guid("D149B7B8-7A88-4F3B-9539-7FA25FDFAB37");

	private static readonly Guid s_SPEED_ConfigDB_requireFileCacheEnabledForDerivedCacheRefreshKillSwitch = new Guid("66C33619-382C-44E5-93B3-266524E3D760");

	private static readonly Guid s_SPEED_ConfigDB_clearRecursionGuardForFutureCacheKillSwitch = new Guid("9a748f6f-581d-4acf-8adc-7916a5bb0777");

	private static readonly Guid s_SPEED_ConfigDB_refreshInMemoryDerivedCollectionCacheOnUpdateKillSwitch = new Guid("204f131a-da81-47f9-9179-442b250737de");

	private static readonly Guid s_SPEED_ConfigDB_invalidateConfigCacheDuringUpgradeBootStrapKillSwitch = new Guid("68a5d062-e680-4d8a-8f7e-fb4bb2213780");

	private static readonly Guid s_SPEED_ConfigDB_deleteObjectCacheDuringUpgradeBootStrapKillSwitch = new Guid("e24dfc3d-3e32-44ba-8bc0-1c037ad71061");

	private static SPVolatileCache<string, bool> FileTests
	{
		get
		{
			if (s_FileTests == null)
			{
				s_FileTests = new SPVolatileCache<string, bool>("SPConfigurationDatabaseDebuggingSettings FileTests cache");
			}
			return s_FileTests;
		}
	}

	public static bool PreloadConfigCache
	{
		get
		{
			bool result = SPSecurity.CurrentProcessIsWebServer() && TestPropertyFileFlag(defaultValue: false, "PreloadConfigCache");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_preloadConfigCacheKillSwitch, "02/05/2016", "preloadConfigCache"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseDerivedCollectionCacheRefresh
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "UseDerivedCollectionCacheRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_useDerivedCollectionCacheRefreshKillSwitch, "02/05/2016", "useDerivedCollectionCacheRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool TrustDerivedCollectionCacheRefresh
	{
		get
		{
			bool result = UseDerivedCollectionCacheRefresh && TestPropertyFileFlag(defaultValue: true, "TrustDerivedCollectionCacheRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_trustDerivedCollectionCacheRefreshKillSwitch, "02/05/2016", "trustDerivedCollectionCacheRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool ValidateDerivedCollectionCacheQuery
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: false, "ValidateDerivedCollectionCacheQuery");
			if (UseDerivedCollectionCacheRefresh && SPKillSwitch.IsActivated(s_SPEED_ConfigDB_validateDerivedCollectionCacheQueryKillSwitch, "02/05/2016", "validateDerivedCollectionCacheQuery"))
			{
				result = true;
			}
			return result;
		}
	}

	internal static bool ValidateDerivedCollectionCacheUpdate
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: false, "ValidateDerivedCollectionCacheUpdate");
			if (UseDerivedCollectionCacheRefresh && SPKillSwitch.IsActivated(s_SPEED_ConfigDB_validateDerivedCollectionCacheUpdateKillSwitch, "02/05/2016", "validateDerivedCollectionCacheUpdate"))
			{
				result = true;
			}
			return result;
		}
	}

	internal static bool SerializeCollectionCacheRefresh
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: false, "SerializeCollectionCacheRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_serializeCollectionCacheRefreshKillSwitch, "02/05/2016", "serializeCollectionCacheRefresh"))
			{
				result = true;
			}
			return result;
		}
	}

	internal static bool MinimalDependentObjectRefresh
	{
		get
		{
			bool result = TestPropertyFileFlag(TrustDerivedCollectionCacheRefresh, "MinimalDependentObjectRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_minimalDependentObjectRefreshKillSwitch, "02/05/2016", "minimalDependentObjectRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool DirtyAllCollectionsOnChange
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: false, "DirtyAllCollectionsOnChange");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_dirtyAllCollectionsOnChangeKillSwitch, "02/05/2016", "dirtyAllCollectionsOnChange"))
			{
				result = true;
			}
			return result;
		}
	}

	internal static bool TreatMissingConfigObjectInWatcherAsDelete
	{
		get
		{
			bool result = TestPropertyFileFlag(TrustDerivedCollectionCacheRefresh, "TreatMissingConfigObjectInWatcherAsDelete");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_treatMissingConfigObjectInWatcherAsDelete, "02/05/2016", "treatMissingConfigObjectInWatcherAsDelete"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool TrustDerivedCollectionCacheForDeletedObjectFetch
	{
		get
		{
			bool result = TestPropertyFileFlag(TrustDerivedCollectionCacheRefresh, "TrustDerivedCollectionCacheForDeletedObjectFetch");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_trustDerivedCollectionCacheForDeletedObjectFetch, "02/19/2016", "trustDerivedCollectionCacheForDeletedObjectFetch"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseSPServerDeleteFileOrDirectoryForCacheFlush
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "UseSPServerDeleteFileOrDirectoryForCacheFlush");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_useSPServerDeleteFileOrDirectoryForCacheFlush, "02/19/2016", "useSPServerDeleteFileOrDirectoryForCacheFlush"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool SkipSetFailureFlagInTimerRefresh
	{
		get
		{
			bool result = TestPropertyFileFlag(TrustDerivedCollectionCacheRefresh, "SkipSetFailureFlagInTimerRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_skipSetFailureFlagInTimerRefreshKillSwitch, "03/23/2016", "skipSetFailureFlagInTimerRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool ValidateAndRefreshDerivedCollectionCache
	{
		get
		{
			bool result = UseDerivedCollectionCacheRefresh && TestPropertyFileFlag(defaultValue: false, "ValidateAndRefreshDerivedCollectionCache");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_validateAndRefreshDerivedCollectionCacheKillSwitch, "03/23/2016", "validateAndRefreshDerivedCollectionCache"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool FullRefreshDerivedCollectionCache
	{
		get
		{
			bool result = UseDerivedCollectionCacheRefresh && TestPropertyFileFlag(defaultValue: true, "FullRefreshDerivedCollectionCache");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_fullRefreshDerivedCollectionCacheKillSwitch, "03/25/2016", "fullRefreshDerivedCollectionCache"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseCacheFileReplaceInsteadOfCopy
	{
		get
		{
			bool result = TestPropertyFileFlag(UseDerivedCollectionCacheRefresh, "UseCacheFileReplaceInsteadOfCopy");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_useCacheFileReplaceInsteadOfCopyKillSwitch, "03/23/2016", "useCacheFileReplaceInsteadOfCopy"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool DeleteUnknownObjectFilesInCollectionCacheRefresh
	{
		get
		{
			bool result = UseDerivedCollectionCacheRefresh && TestPropertyFileFlag(defaultValue: true, "DeleteUnknownObjectFilesInCollectionCacheRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_deleteUnknownObjectCacheFilesInCollectionCacheRefreshKillSwitch, "04/02/2016", "deleteUnknownObjectCacheFilesInCollectionCacheRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseHashTableInsteadOfBinarySearchCode
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: false, "UseHashTableInsteadOfBinarySearchCode");
			if (SPKillSwitch.IsActivated(s_ConfigDB_useHashtableInsteadOfBinarySearchCode, "10/20/2017", "useHashTableInsteadOfSortedList"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseConfigCacheDuringUpgradeSPFarm
	{
		get
		{
			bool result = TrustDerivedCollectionCacheRefresh && TestPropertyFileFlag(defaultValue: true, "UseConfigCacheDuringUpgradeSPFarm");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_useConfigCacheDuringUpgradeSPFarmKillSwitch, "05/14/2016", "useConfigCacheDuringUpgradeSPFarm"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool UseRefreshCacheFlagsInSproc
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "UseRefreshCacheFlagsInSproc");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_useRefreshCacheFlagsInSprocKillSwitch, "05/19/2016", "useRefreshCacheFlagsInSproc"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool RequireFileCacheEnabledForDerivedCacheRefresh
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "RequireFileCacheEnabledForDerivedCacheRefresh");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_requireFileCacheEnabledForDerivedCacheRefreshKillSwitch, "05/19/2016", "requireFileCacheEnabledForDerivedCacheRefresh"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool ClearRecursionGuardForFutureCache
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "ClearRecursionGuardForFutureCache");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_clearRecursionGuardForFutureCacheKillSwitch, "06/01/2016", "clearRecursionGuardForFutureCache"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool RefreshInMemoryDerivedCollectionCacheOnUpdate
	{
		get
		{
			bool result = TestPropertyFileFlag(defaultValue: true, "RefreshInMemoryDerivedCollectionCacheOnUpdate");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_refreshInMemoryDerivedCollectionCacheOnUpdateKillSwitch, "06/01/2016", "refreshInMemoryDerivedCollectionCacheOnUpdate"))
			{
				result = false;
			}
			return result;
		}
	}

	internal static bool InvalidateConfigCacheDuringUpgradeBootStrap
	{
		get
		{
			bool result = !TrustDerivedCollectionCacheRefresh || TestPropertyFileFlag(defaultValue: false, "InvalidateConfigCacheDuringUpgradeBootStrap");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_invalidateConfigCacheDuringUpgradeBootStrapKillSwitch, "06/03/2016", "invalidateConfigCacheDuringUpgradeBootStrap"))
			{
				result = true;
			}
			return result;
		}
	}

	internal static bool DeleteObjectCacheDuringUpgradeBootStrap
	{
		get
		{
			bool result = !TrustDerivedCollectionCacheRefresh || TestPropertyFileFlag(defaultValue: false, "DeleteObjectCacheDuringUpgradeBootStrap");
			if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_deleteObjectCacheDuringUpgradeBootStrapKillSwitch, "01/22/2018", "deleteObjectCacheDuringUpgradeBootStrap"))
			{
				result = true;
			}
			return result;
		}
	}

	public static void ClearCache()
	{
		ULS.SendTraceTag(18127011u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPConfigurationDatabaseDebuggingSettings.ClearCache()");
		FileTests.Clear();
	}

	public static bool TestFileFlag(string flagName, bool defaultValue)
	{
		string text = flagName + ".ini";
		bool retval = defaultValue;
		if (defaultValue)
		{
			text = "No" + text;
		}
		if (!FileTests.TryGetValue(text, out retval))
		{
			retval = defaultValue;
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					if (File.Exists(Path.Combine(SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath, text)))
					{
						retval = !defaultValue;
					}
				}
				catch
				{
				}
			}
			FileTests[text] = retval;
		}
		return retval;
	}

	private static bool TestPropertyFileFlag(bool defaultValue, [CallerMemberName] string flagName = "")
	{
		return TestFileFlag(flagName, defaultValue);
	}
}
