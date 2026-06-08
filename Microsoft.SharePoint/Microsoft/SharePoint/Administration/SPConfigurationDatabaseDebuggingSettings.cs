using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007CD RID: 1997
	internal class SPConfigurationDatabaseDebuggingSettings
	{
		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x06004E72 RID: 20082 RVA: 0x002612A0 File Offset: 0x0025F4A0
		private static SPVolatileCache<string, bool> FileTests
		{
			get
			{
				if (SPConfigurationDatabaseDebuggingSettings.s_FileTests == null)
				{
					SPConfigurationDatabaseDebuggingSettings.s_FileTests = new SPVolatileCache<string, bool>("SPConfigurationDatabaseDebuggingSettings FileTests cache");
				}
				return SPConfigurationDatabaseDebuggingSettings.s_FileTests;
			}
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x002612BD File Offset: 0x0025F4BD
		public static void ClearCache()
		{
			ULS.SendTraceTag(18127011U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "SPConfigurationDatabaseDebuggingSettings.ClearCache()");
			SPConfigurationDatabaseDebuggingSettings.FileTests.Clear();
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x002612E0 File Offset: 0x0025F4E0
		public static bool TestFileFlag(string flagName, bool defaultValue)
		{
			string text = flagName + ".ini";
			bool flag = defaultValue;
			if (defaultValue)
			{
				text = "No" + text;
			}
			if (!SPConfigurationDatabaseDebuggingSettings.FileTests.TryGetValue(text, out flag))
			{
				flag = defaultValue;
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						if (File.Exists(Path.Combine(SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath, text)))
						{
							flag = !defaultValue;
						}
					}
					catch
					{
					}
				}
				SPConfigurationDatabaseDebuggingSettings.FileTests[text] = flag;
			}
			return flag;
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x00261374 File Offset: 0x0025F574
		private static bool TestPropertyFileFlag(bool defaultValue, [CallerMemberName] string flagName = "")
		{
			return SPConfigurationDatabaseDebuggingSettings.TestFileFlag(flagName, defaultValue);
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x06004E76 RID: 20086 RVA: 0x00261380 File Offset: 0x0025F580
		public static bool PreloadConfigCache
		{
			get
			{
				bool flag = SPSecurity.CurrentProcessIsWebServer() && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "PreloadConfigCache");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_preloadConfigCacheKillSwitch, "02/05/2016", "preloadConfigCache"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x06004E77 RID: 20087 RVA: 0x002613BC File Offset: 0x0025F5BC
		internal static bool UseDerivedCollectionCacheRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "UseDerivedCollectionCacheRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_useDerivedCollectionCacheRefreshKillSwitch, "02/05/2016", "useDerivedCollectionCacheRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x06004E78 RID: 20088 RVA: 0x002613F0 File Offset: 0x0025F5F0
		internal static bool TrustDerivedCollectionCacheRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "TrustDerivedCollectionCacheRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_trustDerivedCollectionCacheRefreshKillSwitch, "02/05/2016", "trustDerivedCollectionCacheRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x06004E79 RID: 20089 RVA: 0x0026142C File Offset: 0x0025F62C
		internal static bool ValidateDerivedCollectionCacheQuery
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "ValidateDerivedCollectionCacheQuery");
				if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_validateDerivedCollectionCacheQueryKillSwitch, "02/05/2016", "validateDerivedCollectionCacheQuery"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x06004E7A RID: 20090 RVA: 0x00261468 File Offset: 0x0025F668
		internal static bool ValidateDerivedCollectionCacheUpdate
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "ValidateDerivedCollectionCacheUpdate");
				if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_validateDerivedCollectionCacheUpdateKillSwitch, "02/05/2016", "validateDerivedCollectionCacheUpdate"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x06004E7B RID: 20091 RVA: 0x002614A4 File Offset: 0x0025F6A4
		internal static bool SerializeCollectionCacheRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "SerializeCollectionCacheRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_serializeCollectionCacheRefreshKillSwitch, "02/05/2016", "serializeCollectionCacheRefresh"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x06004E7C RID: 20092 RVA: 0x002614D8 File Offset: 0x0025F6D8
		internal static bool MinimalDependentObjectRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh, "MinimalDependentObjectRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_minimalDependentObjectRefreshKillSwitch, "02/05/2016", "minimalDependentObjectRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x06004E7D RID: 20093 RVA: 0x00261510 File Offset: 0x0025F710
		internal static bool DirtyAllCollectionsOnChange
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "DirtyAllCollectionsOnChange");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_dirtyAllCollectionsOnChangeKillSwitch, "02/05/2016", "dirtyAllCollectionsOnChange"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x06004E7E RID: 20094 RVA: 0x00261544 File Offset: 0x0025F744
		internal static bool TreatMissingConfigObjectInWatcherAsDelete
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh, "TreatMissingConfigObjectInWatcherAsDelete");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_treatMissingConfigObjectInWatcherAsDelete, "02/05/2016", "treatMissingConfigObjectInWatcherAsDelete"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x06004E7F RID: 20095 RVA: 0x0026157C File Offset: 0x0025F77C
		internal static bool TrustDerivedCollectionCacheForDeletedObjectFetch
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh, "TrustDerivedCollectionCacheForDeletedObjectFetch");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_trustDerivedCollectionCacheForDeletedObjectFetch, "02/19/2016", "trustDerivedCollectionCacheForDeletedObjectFetch"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x06004E80 RID: 20096 RVA: 0x002615B4 File Offset: 0x0025F7B4
		internal static bool UseSPServerDeleteFileOrDirectoryForCacheFlush
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "UseSPServerDeleteFileOrDirectoryForCacheFlush");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_useSPServerDeleteFileOrDirectoryForCacheFlush, "02/19/2016", "useSPServerDeleteFileOrDirectoryForCacheFlush"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x06004E81 RID: 20097 RVA: 0x002615E8 File Offset: 0x0025F7E8
		internal static bool SkipSetFailureFlagInTimerRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh, "SkipSetFailureFlagInTimerRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_skipSetFailureFlagInTimerRefreshKillSwitch, "03/23/2016", "skipSetFailureFlagInTimerRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x06004E82 RID: 20098 RVA: 0x00261620 File Offset: 0x0025F820
		internal static bool ValidateAndRefreshDerivedCollectionCache
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "ValidateAndRefreshDerivedCollectionCache");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_validateAndRefreshDerivedCollectionCacheKillSwitch, "03/23/2016", "validateAndRefreshDerivedCollectionCache"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x06004E83 RID: 20099 RVA: 0x0026165C File Offset: 0x0025F85C
		internal static bool FullRefreshDerivedCollectionCache
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "FullRefreshDerivedCollectionCache");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_fullRefreshDerivedCollectionCacheKillSwitch, "03/25/2016", "fullRefreshDerivedCollectionCache"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x06004E84 RID: 20100 RVA: 0x00261698 File Offset: 0x0025F898
		internal static bool UseCacheFileReplaceInsteadOfCopy
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh, "UseCacheFileReplaceInsteadOfCopy");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_useCacheFileReplaceInsteadOfCopyKillSwitch, "03/23/2016", "useCacheFileReplaceInsteadOfCopy"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x06004E85 RID: 20101 RVA: 0x002616D0 File Offset: 0x0025F8D0
		internal static bool DeleteUnknownObjectFilesInCollectionCacheRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "DeleteUnknownObjectFilesInCollectionCacheRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_deleteUnknownObjectCacheFilesInCollectionCacheRefreshKillSwitch, "04/02/2016", "deleteUnknownObjectCacheFilesInCollectionCacheRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x06004E86 RID: 20102 RVA: 0x0026170C File Offset: 0x0025F90C
		internal static bool UseHashTableInsteadOfBinarySearchCode
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "UseHashTableInsteadOfBinarySearchCode");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_ConfigDB_useHashtableInsteadOfBinarySearchCode, "10/20/2017", "useHashTableInsteadOfSortedList"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x06004E87 RID: 20103 RVA: 0x00261740 File Offset: 0x0025F940
		internal static bool UseConfigCacheDuringUpgradeSPFarm
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "UseConfigCacheDuringUpgradeSPFarm");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_useConfigCacheDuringUpgradeSPFarmKillSwitch, "05/14/2016", "useConfigCacheDuringUpgradeSPFarm"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x06004E88 RID: 20104 RVA: 0x0026177C File Offset: 0x0025F97C
		internal static bool UseRefreshCacheFlagsInSproc
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "UseRefreshCacheFlagsInSproc");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_useRefreshCacheFlagsInSprocKillSwitch, "05/19/2016", "useRefreshCacheFlagsInSproc"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x06004E89 RID: 20105 RVA: 0x002617B0 File Offset: 0x0025F9B0
		internal static bool RequireFileCacheEnabledForDerivedCacheRefresh
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "RequireFileCacheEnabledForDerivedCacheRefresh");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_requireFileCacheEnabledForDerivedCacheRefreshKillSwitch, "05/19/2016", "requireFileCacheEnabledForDerivedCacheRefresh"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x06004E8A RID: 20106 RVA: 0x002617E4 File Offset: 0x0025F9E4
		internal static bool ClearRecursionGuardForFutureCache
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "ClearRecursionGuardForFutureCache");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_clearRecursionGuardForFutureCacheKillSwitch, "06/01/2016", "clearRecursionGuardForFutureCache"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x06004E8B RID: 20107 RVA: 0x00261818 File Offset: 0x0025FA18
		internal static bool RefreshInMemoryDerivedCollectionCacheOnUpdate
		{
			get
			{
				bool flag = SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(true, "RefreshInMemoryDerivedCollectionCacheOnUpdate");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_refreshInMemoryDerivedCollectionCacheOnUpdateKillSwitch, "06/01/2016", "refreshInMemoryDerivedCollectionCacheOnUpdate"))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x06004E8C RID: 20108 RVA: 0x0026184C File Offset: 0x0025FA4C
		internal static bool InvalidateConfigCacheDuringUpgradeBootStrap
		{
			get
			{
				bool flag = !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh || SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "InvalidateConfigCacheDuringUpgradeBootStrap");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_invalidateConfigCacheDuringUpgradeBootStrapKillSwitch, "06/03/2016", "invalidateConfigCacheDuringUpgradeBootStrap"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x06004E8D RID: 20109 RVA: 0x00261888 File Offset: 0x0025FA88
		internal static bool DeleteObjectCacheDuringUpgradeBootStrap
		{
			get
			{
				bool flag = !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh || SPConfigurationDatabaseDebuggingSettings.TestPropertyFileFlag(false, "DeleteObjectCacheDuringUpgradeBootStrap");
				if (SPKillSwitch.IsActivated(SPConfigurationDatabaseDebuggingSettings.s_SPEED_ConfigDB_deleteObjectCacheDuringUpgradeBootStrapKillSwitch, "01/22/2018", "deleteObjectCacheDuringUpgradeBootStrap"))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x04002FD4 RID: 12244
		private static SPVolatileCache<string, bool> s_FileTests = null;

		// Token: 0x04002FD5 RID: 12245
		private static readonly Guid s_SPEED_ConfigDB_preloadConfigCacheKillSwitch = new Guid("5790d101-8346-4e9c-a947-9b0bee56e191");

		// Token: 0x04002FD6 RID: 12246
		private static readonly Guid s_SPEED_ConfigDB_useDerivedCollectionCacheRefreshKillSwitch = new Guid("047d228f-4b60-4734-ae15-6cfb23559a26");

		// Token: 0x04002FD7 RID: 12247
		private static readonly Guid s_SPEED_ConfigDB_trustDerivedCollectionCacheRefreshKillSwitch = new Guid("352c8455-84ca-46a8-ae05-606151b4be01");

		// Token: 0x04002FD8 RID: 12248
		private static readonly Guid s_SPEED_ConfigDB_validateDerivedCollectionCacheQueryKillSwitch = new Guid("31a557a5-c6be-4da3-a2a5-ea9fe3b1f3b0");

		// Token: 0x04002FD9 RID: 12249
		private static readonly Guid s_SPEED_ConfigDB_validateDerivedCollectionCacheUpdateKillSwitch = new Guid("da681c03-16d0-47a1-888b-4a140d8f70d2");

		// Token: 0x04002FDA RID: 12250
		private static readonly Guid s_SPEED_ConfigDB_serializeCollectionCacheRefreshKillSwitch = new Guid("e2e0087d-bd80-4725-981e-8e0a3bc46d29");

		// Token: 0x04002FDB RID: 12251
		private static readonly Guid s_SPEED_ConfigDB_minimalDependentObjectRefreshKillSwitch = new Guid("fa5ef393-9384-467f-bd70-eaf0b59dea9b");

		// Token: 0x04002FDC RID: 12252
		private static readonly Guid s_SPEED_ConfigDB_dirtyAllCollectionsOnChangeKillSwitch = new Guid("2eafd664-9eb3-4ab3-b503-29162f3f8039");

		// Token: 0x04002FDD RID: 12253
		private static readonly Guid s_SPEED_ConfigDB_treatMissingConfigObjectInWatcherAsDelete = new Guid("2e16f58c-700d-4e9a-b33d-6c0bf788d097");

		// Token: 0x04002FDE RID: 12254
		private static readonly Guid s_SPEED_ConfigDB_trustDerivedCollectionCacheForDeletedObjectFetch = new Guid("70f420cc-bf2d-4470-826e-3cb920d49543");

		// Token: 0x04002FDF RID: 12255
		private static readonly Guid s_SPEED_ConfigDB_useSPServerDeleteFileOrDirectoryForCacheFlush = new Guid("e824cda4-922b-4cec-823f-7fe9a60c8d21");

		// Token: 0x04002FE0 RID: 12256
		private static readonly Guid s_SPEED_ConfigDB_skipSetFailureFlagInTimerRefreshKillSwitch = new Guid("8F882A59-2D5E-4E2F-95B0-0216A4A494EF");

		// Token: 0x04002FE1 RID: 12257
		private static readonly Guid s_SPEED_ConfigDB_validateAndRefreshDerivedCollectionCacheKillSwitch = new Guid("8CD796F9-662D-4753-93D8-7204DD958337");

		// Token: 0x04002FE2 RID: 12258
		private static readonly Guid s_SPEED_ConfigDB_fullRefreshDerivedCollectionCacheKillSwitch = new Guid("BB4C90E0-5AB7-4C4C-AD2E-B7E2B633D541");

		// Token: 0x04002FE3 RID: 12259
		private static readonly Guid s_SPEED_ConfigDB_useCacheFileReplaceInsteadOfCopyKillSwitch = new Guid("d319e2bf-c3f7-44e4-935a-940aa2047371");

		// Token: 0x04002FE4 RID: 12260
		private static readonly Guid s_SPEED_ConfigDB_deleteUnknownObjectCacheFilesInCollectionCacheRefreshKillSwitch = new Guid("6E8C10F0-5081-48DB-9691-7449FE44EF0D");

		// Token: 0x04002FE5 RID: 12261
		private static readonly Guid s_ConfigDB_useHashtableInsteadOfBinarySearchCode = new Guid("DFADC43D-B6D9-4482-9FCB-FDF5E55D726D");

		// Token: 0x04002FE6 RID: 12262
		private static readonly Guid s_SPEED_ConfigDB_useConfigCacheDuringUpgradeSPFarmKillSwitch = new Guid("F21925A7-640D-49EF-AE2F-1973EB956C8C");

		// Token: 0x04002FE7 RID: 12263
		private static readonly Guid s_SPEED_ConfigDB_useRefreshCacheFlagsInSprocKillSwitch = new Guid("D149B7B8-7A88-4F3B-9539-7FA25FDFAB37");

		// Token: 0x04002FE8 RID: 12264
		private static readonly Guid s_SPEED_ConfigDB_requireFileCacheEnabledForDerivedCacheRefreshKillSwitch = new Guid("66C33619-382C-44E5-93B3-266524E3D760");

		// Token: 0x04002FE9 RID: 12265
		private static readonly Guid s_SPEED_ConfigDB_clearRecursionGuardForFutureCacheKillSwitch = new Guid("9a748f6f-581d-4acf-8adc-7916a5bb0777");

		// Token: 0x04002FEA RID: 12266
		private static readonly Guid s_SPEED_ConfigDB_refreshInMemoryDerivedCollectionCacheOnUpdateKillSwitch = new Guid("204f131a-da81-47f9-9179-442b250737de");

		// Token: 0x04002FEB RID: 12267
		private static readonly Guid s_SPEED_ConfigDB_invalidateConfigCacheDuringUpgradeBootStrapKillSwitch = new Guid("68a5d062-e680-4d8a-8f7e-fb4bb2213780");

		// Token: 0x04002FEC RID: 12268
		private static readonly Guid s_SPEED_ConfigDB_deleteObjectCacheDuringUpgradeBootStrapKillSwitch = new Guid("e24dfc3d-3e32-44ba-8bc0-1c037ad71061");
	}
}
