using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

[UrlSource]
internal sealed class SPUserCodeSolutionDeploymentGroup : SPBackupUpgradeAppDeploymentGroup, IConnectionStringDestination, IFinalDeploy, ITokenSource, ISearchConfigSource
{
	internal class UpgradeHelper
	{
		private SPUserCodeSolutionDeploymentGroup m_userCodeSolutionDeploymentGroup;

		internal bool UseLogicOnlyUpgrade
		{
			get
			{
				string appInstallationProperty = m_userCodeSolutionDeploymentGroup.GetAppInstallationProperty("UseLogicUpgrade");
				if (appInstallationProperty != null)
				{
					return bool.Parse(appInstallationProperty);
				}
				return false;
			}
		}

		public UpgradeHelper(SPUserCodeSolutionDeploymentGroup sPUserCodeSolutionDeploymentGroup)
		{
			m_userCodeSolutionDeploymentGroup = sPUserCodeSolutionDeploymentGroup;
		}

		internal bool CheckForLogicUpgradeByInstallingNewSolution(SPSite installSite, out List<string> appWebFiles)
		{
			bool flag = true;
			appWebFiles = new List<string>();
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Check for logic Upgrade by installing solution")))
			{
				using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
				{
					if (sPAppPackage.AppManifest.UpgradedEventEndpoint != null)
					{
						ULS.SendTraceTag(3768911u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CheckForLogicUpgradeByInstallingNewSolution: Not using logic upgrade because Upgrade event callout exists for the app package.");
						flag = false;
					}
					else
					{
						Guid containerWebIdFromAppInstallationProperties = m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
						using SPWeb sPWeb = installSite.OpenWeb(containerWebIdFromAppInstallationProperties);
						SPUserSolution sPUserSolution = null;
						SPUserCodeSolutionAppPart userCodePartFromPartCollection = GetUserCodePartFromPartCollection(sPAppPackage.AppParts);
						SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
						Dictionary<string, SPUserSolutionFile> solutionFiles = new Dictionary<string, SPUserSolutionFile>();
						SPUserSolution solutionFromPackage = userCodeSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, SPSolutionLevel.Installing, null, sPWeb, formatSolutionFiles: true, out solutionFiles);
						SPUserCodeSolutionPackage.AddToSolutionsTable(sPWeb.Site, solutionFromPackage, userCodeSolutionPackage.SolutionHash, -1, solutionFiles);
						SPUserSolutionCollection sPUserSolutionCollection = new SPUserSolutionCollection(sPWeb, SPSolutionLevel.Installing);
						sPUserSolution = sPUserSolutionCollection[userCodeSolutionPackage.SolutionId];
						List<SPUserSolution> list = new List<SPUserSolution>();
						list.Add(sPUserSolution);
						List<SPUserSolution> solutions = list;
						SPUserSolutionListFeatureDefinitionProvider sPUserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(solutions, installSite.CompatibilityLevel);
						SPFeatureDefinitionCollection featureDefinitions = sPUserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
						foreach (SPFeatureDefinition item in featureDefinitions)
						{
							SPFeature sPFeature = sPWeb.Features[item.Id];
							if (sPFeature == null)
							{
								ULS.SendTraceTag(3768912u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because new features exist in the new solution.");
								flag = false;
								break;
							}
							foreach (SPFeatureUpgradeAction upgradeAction in item.UpgradeActions)
							{
								if (!SPVersionRange.InRange(upgradeAction.VersionRange, sPFeature.Version))
								{
									continue;
								}
								if (!(upgradeAction is SPApplyElementManifestsUpgradeAction sPApplyElementManifestsUpgradeAction))
								{
									ULS.SendTraceTag(3768913u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because unsupported upgrade actions exist in the new solution.");
									flag = false;
									break;
								}
								SPElementDefinitionCollection sPElementDefinitionCollection = new SPElementDefinitionCollection(item, CultureInfo.InvariantCulture);
								SPFeatureDefinition.AddElementDefinitionsToCollection(CultureInfo.InvariantCulture, sPElementDefinitionCollection, sPApplyElementManifestsUpgradeAction.ElementManifests);
								foreach (SPElementDefinition item2 in (IEnumerable)sPElementDefinitionCollection)
								{
									if (!item2.SupportsAppLogicUpgrade(sPWeb))
									{
										ULS.SendTraceTag(3768914u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because unsupported elements exist in the new solution. Unsupported element type {0}", item2.GetType().FullName);
										flag = false;
										break;
									}
									if (item2 is SPModuleElement sPModuleElement)
									{
										appWebFiles.AddRange(sPModuleElement.ModuleFiles);
									}
								}
								if (!flag)
								{
									break;
								}
							}
							if (!flag)
							{
								break;
							}
						}
					}
				}
				m_userCodeSolutionDeploymentGroup.SetAppInstallationProperty("UseLogicUpgrade", flag.ToString(CultureInfo.InvariantCulture));
				return flag;
			}
		}

		internal void CleanupNonActiveSolutions()
		{
			using SPSite sPSite = new SPSite(m_userCodeSolutionDeploymentGroup.SiteId);
			using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(m_userCodeSolutionDeploymentGroup.GetAppPackageStream());
			Guid containerWebIdFromAppInstallationProperties = m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
			Guid solutionId = GetUserCodePartFromPartCollection(sPAppPackage.AppParts).UserCodeSolutionPackage.SolutionId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CleanUpPreviousSolutionInstallData(m_userCodeSolutionDeploymentGroup.SiteId, containerWebIdFromAppInstallationProperties, solutionId);
			sPSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(3768915u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CleanUpPreviousSolutionInstallData Sql Error {0}. SolutionId {1}, WebId {2}", sPSqlCommand.ReturnValue, solutionId, containerWebIdFromAppInstallationProperties);
			}
		}

		internal bool ExportToFile(string firstFilePath, SPWeb containerWeb, List<string> appWebFiles)
		{
			SPAppWebBackup sPAppWebBackup = new SPAppWebBackup(containerWeb);
			if (appWebFiles != null)
			{
				List<string> list = new List<string>(appWebFiles.Count);
				foreach (string appWebFile in appWebFiles)
				{
					SPResourcePath path = SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(appWebFile, allowHashParameter: false));
					if (containerWeb.GetFile(path).CheckExists())
					{
						list.Add(appWebFile);
					}
				}
				if (list.Count > 0)
				{
					sPAppWebBackup.ExportToFile(firstFilePath, list);
					return true;
				}
			}
			return false;
		}

		internal void CloneFeaturesForLogicUpgrade(SPSite installSite)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Clone Features for logic Upgrade")))
			{
				using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(m_userCodeSolutionDeploymentGroup.GetAppPackageStream());
				Guid containerWebIdFromAppInstallationProperties = m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
				using SPWeb sPWeb = installSite.OpenWeb(containerWebIdFromAppInstallationProperties);
				SPUserCodeSolutionAppPart userCodePartFromPartCollection = GetUserCodePartFromPartCollection(sPAppPackage.AppParts);
				SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
				SPUserSolution sPUserSolution = null;
				SPUserSolutionCollection sPUserSolutionCollection = new SPUserSolutionCollection(sPWeb, SPSolutionLevel.Installing);
				sPUserSolution = sPUserSolutionCollection[userCodeSolutionPackage.SolutionId];
				List<SPUserSolution> list = new List<SPUserSolution>();
				list.Add(sPUserSolution);
				List<SPUserSolution> solutions = list;
				SPUserSolutionListFeatureDefinitionProvider sPUserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(solutions, installSite.CompatibilityLevel);
				SPFeatureDefinitionCollection featureDefinitions = sPUserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
				m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_FeatureClone");
				foreach (SPFeature item in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(sPUserSolution, installSite, sPWeb, ignoreSolutionLevel: true))
				{
					SPFeatureDefinition sPFeatureDefinition = featureDefinitions[item.DefinitionId];
					if (!(null != sPFeatureDefinition))
					{
						continue;
					}
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CloneFeature(installSite.ID, containerWebIdFromAppInstallationProperties, item.DefinitionId, sPUserSolution.SolutionId, containerWebIdFromAppInstallationProperties, (int)item.SolutionLevel, (int)sPFeatureDefinition.SPFeatureDefinitionContext.SolutionLevel);
					installSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "proc_CloneFeature Sql Error {0}. Job: {1} WebUrl: {2} Feature: {3}", sPSqlCommand.ReturnValue, m_userCodeSolutionDeploymentGroup.JobId, sPWeb.Url, item.DefinitionId);
						ULS.SendTraceTag(3768918u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
			}
		}

		internal void UpgradeOriginalWeb(SPSite site)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Upgrade Web for logic Upgrade")))
			{
				using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(m_userCodeSolutionDeploymentGroup.GetAppPackageStream());
				Guid containerWebIdFromAppInstallationProperties = m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
				SPUserCodeSolutionAppPart userCodePartFromPartCollection = GetUserCodePartFromPartCollection(sPAppPackage.AppParts);
				SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
				using SPWeb sPWeb = site.OpenWeb(containerWebIdFromAppInstallationProperties);
				SPUserSolution sPUserSolution = null;
				SPUserSolutionCollection sPUserSolutionCollection = new SPUserSolutionCollection(sPWeb, SPSolutionLevel.Installing);
				sPUserSolution = sPUserSolutionCollection[userCodeSolutionPackage.SolutionId];
				List<SPUserSolution> list = new List<SPUserSolution>();
				list.Add(sPUserSolution);
				List<SPUserSolution> solutions = list;
				SPUserSolutionListFeatureDefinitionProvider sPUserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(solutions, site.CompatibilityLevel);
				SPFeatureDefinitionCollection featureDefinitions = sPUserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
				m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_FeatureUpgrade");
				foreach (SPFeature item in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(sPUserSolution, site, sPWeb, ignoreSolutionLevel: true))
				{
					SPFeatureDefinition sPFeatureDefinition = featureDefinitions[item.DefinitionId];
					if (null != sPFeatureDefinition)
					{
						SPFeature sPFeature = new SPFeature(sPFeatureDefinition, null, sPWeb, item.Version, null);
						IEnumerable<Exception> upgradeExceptions = sPFeature.Upgrade(force: false);
						if (!SPUserSolutionCollection.ValidateFeatureUpgradeSucceeded(sPFeature, upgradeExceptions, out var errorMessage))
						{
							ULS.SendTraceTag(3768919u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Encountered failure upgrading features in the app web. Error Message: {0}", errorMessage);
							throw new SPException(errorMessage);
						}
					}
				}
				m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
				m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_ContentDatabase");
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionSwap(site.ID, containerWebIdFromAppInstallationProperties, userCodeSolutionPackage.SolutionId))
				{
					site.SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "proc_TargetWebSolutionSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[3] { sPSqlCommand.ReturnValue, userCodeSolutionPackage.SolutionId, containerWebIdFromAppInstallationProperties });
						ULS.SendTraceTag(3768920u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
			}
		}

		internal void RestoreOriginalWeb(SPSite site, SPWeb containerWeb, string containerWebName, Guid containerWebId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Restore Web for logic Upgrade")))
			{
				RestorePrimePackage(containerWeb, containerWebName);
				using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(m_userCodeSolutionDeploymentGroup.GetAppPackageStream());
				Guid solutionId = GetUserCodePartFromPartCollection(sPAppPackage.AppParts).UserCodeSolutionPackage.SolutionId;
				m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_ContentDatabase");
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionRollbackSwap(site.ID, containerWebId, solutionId))
				{
					site.SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "proc_TargetWebSolutionRollbackSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[3] { sPSqlCommand.ReturnValue, solutionId, containerWebId });
						ULS.SendTraceTag(3768921u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
			}
		}

		internal void RestorePrimePackage(SPWeb containerWeb, string containerWebName)
		{
			string appInstallationProperty = m_userCodeSolutionDeploymentGroup.GetAppInstallationProperty("BackupFileCount");
			int num = int.Parse(appInstallationProperty, CultureInfo.InvariantCulture);
			if (num > 0)
			{
				m_userCodeSolutionDeploymentGroup.RestoreWeb(containerWeb, containerWebName, preserveIds: true, doWebRename: false);
			}
			else
			{
				ULS.SendTraceTag(6354259u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "No PRIME package to restore for this app");
			}
		}
	}

	private const string DefaultAppWebTemplate = "APP#0";

	internal const string ContainerWebNamePropertyName = "containerWebName";

	internal const string ContainerWebIdPropertyName = "containerWebId";

	internal const string OriginalContainerWebIdKey = "OriginalContainerWebId";

	internal const string OriginalCopyWebIdKey = "OriginalCopyWebId";

	internal const string DbCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

	internal const string DbName = "DbName";

	internal const string ServerReferenceId = "ServerReferenceId";

	internal const string BackupFileCountKey = "BackupFileCount";

	private const string BackupFileNameKey = "BackupFileName";

	private const string AppUpgradeBackupPrefix = "AppUpgradeBackup";

	private const string UseLogicUpgradeKey = "UseLogicUpgrade";

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPUserCodeSolutionDeploymentGroupTaskData sPUserCodeSolutionDeploymentGroupTaskData = value as SPUserCodeSolutionDeploymentGroupTaskData;
			taskState = sPUserCodeSolutionDeploymentGroupTaskData;
		}
	}

	public SPUserCodeSolutionDeploymentGroup()
	{
	}

	private static SPUserCodeSolutionAppPart GetUserCodePartFromPartCollection(IEnumerable<SPAppPart> appParts)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: GetUserCodePartFromPartCollection")))
		{
			ULS.SendTraceTag(1050846u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetUserCodePartFromPartCollection: Looking for user code part in collection");
			SPUserCodeSolutionAppPart result = null;
			foreach (SPAppPart appPart in appParts)
			{
				if (appPart is SPUserCodeSolutionAppPart sPUserCodeSolutionAppPart)
				{
					result = sPUserCodeSolutionAppPart;
				}
			}
			return result;
		}
	}

	internal SPUserCodeSolutionDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPUserCodeSolutionDeploymentGroupTaskData())
	{
		if (appParts.Count() != 1)
		{
			throw new ArgumentOutOfRangeException("appParts");
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		try
		{
			SPFarm local = SPFarm.Local;
			object obj = local.Properties["ExtendedAppWebTimeout"];
			if (obj != null)
			{
				return (int)obj;
			}
		}
		catch (Exception)
		{
		}
		return 10;
	}

	public override TaskSuccess Deploy()
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			if (!SPUtility.CanInstallAppsInSite(sPSite))
			{
				PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_AppsDisabled");
				SPUtility.ThrowSPExceptionWithTraceTag(1872903u, ULSCat.msoulscat_WSS_AppDeployment, "GenericAppsCannotBeInstalledFailureDuringAppDeployment");
			}
			sPSite.EnsureAppSiteDomainPrefix(overwrite: false);
			using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
			ULS.SendTraceTag(1050850u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Deploying user code solution deployment group under target web {0}", sPWeb.Url);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, base.AppInstanceId);
			using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
			string containerWebName = GetContainerWebName(sPAppPackage, sPWeb);
			ULS.SendTraceTag(1052672u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Creating container web at {0}", containerWebName);
			SetAppInstallationProperty("containerWebName", containerWebName);
			if (!appInstance.InstallationLocaleSettings.TryFindFallbackLanguage(sPSite.CompatibilityLevel, out var lcid))
			{
				PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_UserCode_AppWebLanguageCannotBeDetermined");
				SPUtility.ThrowSPExceptionWithTraceTag(2470626u, ULSCat.msoulscat_WSS_AppDeployment, "AppLifecycleError_UserCode_AppWebLanguageCannotBeDetermined");
			}
			string strWebTemplate = null;
			string strTitle = ((!string.IsNullOrWhiteSpace(sPAppPackage.AppManifest.TitleToken)) ? sPAppPackage.AppManifest.FindResourceEntry(sPAppPackage.AppManifest.TitleToken, (int)lcid) : sPAppPackage.AppManifest.Title);
			SPUserSolution solution;
			using (SPWeb sPWeb2 = sPWeb.Webs.Add(containerWebName, strTitle, null, lcid, strWebTemplate, useUniquePermissions: false, bConvertIfThere: false, base.AppInstanceId))
			{
				if (sPAppPackage.AppManifest.SupportedLanguages.Count == 0)
				{
					sPWeb2.RegionalSettings = sPWeb.RegionalSettings;
					sPWeb2.Update();
				}
				else if (lcid != (uint)appInstance.InstallationLocaleSettings.LocaleId)
				{
					sPWeb2.RegionalSettings.LocaleId = (uint)appInstance.InstallationLocaleSettings.LocaleId;
					sPWeb2.Update();
				}
				string text = null;
				SPUserCodeSolutionAppPart userCodePartFromPartCollection = GetUserCodePartFromPartCollection(sPAppPackage.AppParts);
				ULS.SendTraceTag(1052673u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Adding solution to container web at {0}", containerWebName);
				solution = AddOrUpgradeSolution(sPWeb2, userCodePartFromPartCollection.UserCodeSolutionPackage, isUpgrade: false);
				text = sPAppPackage.AppManifest.WebTemplateId;
				if (text == null)
				{
					text = "APP#0";
				}
				sPWeb2.ExcludeFromOfflineClient = true;
				sPWeb2.ThemedCssFolderUrl = sPWeb.ThemedCssFolderUrl;
				sPWeb2.Update();
				PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Activation");
				ActivateWebTemplateFeaturesInSolution(sPWeb2, solution);
				PopErrorFromContext();
				ULS.SendTraceTag(1052674u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Applying web template to web at {0}", containerWebName);
				PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Template");
				FindAndApplyWebTemplate(sPWeb2, lcid, text);
				PopErrorFromContext();
			}
			using SPWeb sPWeb3 = sPWeb.Webs[containerWebName];
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Activation");
			ActivateSolution(sPWeb3, solution);
			PopErrorFromContext();
			SPAppInstance.SetAppWebById(sPWeb3.ID, base.SiteId, base.AppInstanceId);
			SetAppInstallationProperty("containerWebId", sPWeb3.ID.ToString());
			GrantPermissions(sPWeb3, appInstance);
			if (!SPKillSwitch.IsActivated(SPUtility.LoggingForAppWebDNSEntriesKillSwitch, "03/05/2018", "Log more info when creating app web dns entries"))
			{
				ULS.SendTraceTag(36475489u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Not registering cloud DNS entry");
			}
			ULS.SendTraceTag(1052675u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Completed deploying user code solution deployment group under target web {0}", sPWeb.Url);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	private static string GetContainerWebName(SPAppPackage package, SPWeb parentWeb)
	{
		string name = package.AppManifest.Name;
		if (name == null)
		{
			return Guid.NewGuid().ToString();
		}
		return GetNextUntakenName(name, parentWeb);
	}

	private static string GetNextUntakenName(string name, SPWeb parentWeb)
	{
		SPWebCollection webs = parentWeb.Webs;
		ICollection<string> collection = new List<string>();
		foreach (SPWeb item in webs)
		{
			collection.Add(item.Name);
		}
		SPFolderCollection subFolders = parentWeb.RootFolder.SubFolders;
		foreach (SPFolder item2 in subFolders)
		{
			collection.Add(item2.Path.DecodedUrl);
		}
		SPFileCollection files = parentWeb.RootFolder.Files;
		foreach (SPFile item3 in files)
		{
			collection.Add(item3.Path.DecodedUrl);
		}
		string text = name;
		int num = 2;
		while (true)
		{
			bool flag = false;
			foreach (string item4 in collection)
			{
				if (SPUtility.StsCompareStrings(text, item4))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			text = name + num;
			num++;
		}
		return text;
	}

	private static void GrantPermissions(SPWeb web, SPAppInstance instance)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: GrantPermissions")))
		{
			SPAppPrincipalInfo appPrincipal = new SPAppPrincipalInfo(instance.AppPrincipalId);
			SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
			sPAppPrincipalPermissionsManager.AddAppPrincipalToWeb(appPrincipal, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.FullControl));
		}
	}

	private static List<SPListTemplateElement> GetListTemplates(SPUserSolutionCollection collection, SPUserSolution solution)
	{
		List<SPListTemplateElement> list = new List<SPListTemplateElement>();
		foreach (SPFeatureDefinition item2 in collection.GetFeatureDefinitionsInSolution(solution))
		{
			foreach (SPElementDefinition item3 in (IEnumerable)item2.GetElementDefinitions(CultureInfo.InvariantCulture))
			{
				if (item3 is SPListTemplateElement item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static void ConfirmSubset(List<SPListTemplateElement> potentialSubset, List<SPListTemplateElement> potentialSuperset)
	{
		foreach (SPListTemplateElement item in potentialSubset)
		{
			bool flag = false;
			foreach (SPListTemplateElement item2 in potentialSuperset)
			{
				if (EquivalentListTemplates(item, item2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(2883790u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "List template '{0}' was not found in the upgraded app. List templates cannot be removed during an app upgrade.", item.Name);
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotRemoveListTemplates"), new object[1] { item.Name }));
			}
		}
	}

	private static bool EquivalentListTemplates(SPListTemplateElement a, SPListTemplateElement b)
	{
		if (a.Id == b.Id && a.Name == b.Name)
		{
			return a.FeatureDefinition.Id == b.FeatureDefinition.Id;
		}
		return false;
	}

	private static SPUserSolution AddOrUpgradeSolution(SPWeb web, SPUserCodeSolutionPackage solution, bool isUpgrade)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: AddOrUpgradeSolution: webId '{0}', solutionId '{1}'", new object[2] { web.ID, solution.SolutionId })))
		{
			SPUserSolutionCollection solutions = web.Solutions;
			SPUserSolution sPUserSolution2;
			if (isUpgrade)
			{
				SPUserSolution sPUserSolution = solutions[solution.SolutionId];
				if (sPUserSolution == null)
				{
					SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPUserCodeSolutionDeploymentGroup), "AppLifecycleError_UserCode_Upgrade");
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SolutionIdCannotChangeDuringUpgrade"));
				}
				List<SPListTemplateElement> listTemplates = GetListTemplates(solutions, sPUserSolution);
				sPUserSolution2 = solutions.Add(solution);
				web.FlushFeatureDefinitions();
				List<SPListTemplateElement> listTemplates2 = GetListTemplates(solutions, sPUserSolution2);
				ConfirmSubset(listTemplates, listTemplates2);
			}
			else
			{
				sPUserSolution2 = solutions.Add(solution);
			}
			ULS.SendTraceTag(1052676u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: AddOrUpgradeSolution: Added solution");
			return sPUserSolution2;
		}
	}

	private static void ActivateSolution(SPWeb web, SPUserSolution solution)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: ActivateSolution: webId '{0}', solutionId '{1}'", new object[2] { web.ID, solution.SolutionId })))
		{
			SPUserSolutionCollection solutions = web.Solutions;
			solutions.EnsureWebFeaturesActivated(solution);
			ULS.SendTraceTag(2369730u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: ActivateSolution: Activated solution");
		}
	}

	private static void ActivateWebTemplateFeaturesInSolution(SPWeb web, SPUserSolution solution)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: webId '{0}', solutionId '{1}'", new object[2] { web.ID, solution.SolutionId })))
		{
			SPUserSolutionCollection solutions = web.Solutions;
			foreach (SPFeatureDefinition item in solutions.GetFeatureDefinitionsInSolution(solution))
			{
				bool flag = false;
				foreach (SPElementDefinition item2 in (IEnumerable)item.GetElementDefinitions(CultureInfo.InvariantCulture))
				{
					if (item2.ElementType.Equals("WebTemplate", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(2369731u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Activating {0} because it contained a web template", item.FeatureId);
					web.Features.Add(item.FeatureId, force: false, SPFeatureDefinitionScope.Web);
				}
				else
				{
					ULS.SendTraceTag(2369732u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Not activating {0} because it did not contain a web template", item.FeatureId);
				}
			}
			ULS.SendTraceTag(2369733u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Finished activating web template features");
		}
	}

	private static void FindAndApplyWebTemplate(SPWeb containerWeb, uint lcid, string appTemplateName)
	{
		ULS.SendTraceTag(1052678u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "UserCodeSolutionDeploymentGroup: Trying to apply template with name {0}", appTemplateName);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate - webId '{0}', lcid '{1}'", new object[2] { containerWeb.ID, lcid })))
		{
			bool flag = false;
			SPWebTemplateCollection webSolutionSpecifiedWebTemplates = containerWeb.GetWebSolutionSpecifiedWebTemplates(lcid);
			if (!TryApplyWebTemplate(containerWeb, webSolutionSpecifiedWebTemplates, appTemplateName))
			{
				ULS.SendTraceTag(1052679u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate: Did not find template with name {0} in web solutions", appTemplateName);
				SPWebTemplateCollection availableWebTemplates = containerWeb.GetAvailableWebTemplates(lcid);
				if (!TryApplyWebTemplate(containerWeb, availableWebTemplates, appTemplateName))
				{
					ULS.SendTraceTag(1052680u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate: Did not find template with name {0} in site/farm solutions", appTemplateName);
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SpecifiedTemplateNotFound"), new object[1] { appTemplateName }));
				}
			}
		}
	}

	private static bool TryApplyWebTemplate(SPWeb applyToWeb, SPWebTemplateCollection templateCollection, string templateName)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: applyToWeb '{0}', templateName '{1}'", new object[2] { applyToWeb.ID, templateName })))
		{
			foreach (SPWebTemplate item in templateCollection)
			{
				if (item.Name.Equals(templateName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1052682u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: Applying template {0}", item.Name);
					applyToWeb.ApplyWebTemplate(item);
					ULS.SendTraceTag(1052683u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: Applied template {0}", item.Name);
					applyToWeb.ClearFeatures();
					return true;
				}
			}
			return false;
		}
	}

	public override TaskSuccess Rollback()
	{
		string appInstallationProperty = GetAppInstallationProperty("containerWebName");
		if (appInstallationProperty == null)
		{
			ULS.SendTraceTag(1052684u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Rollback is not needed; the app web was not created.");
			return new BooleanTaskSuccess(s: true);
		}
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		PopErrorFromContext();
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		using (sPSite)
		{
			ULS.SendTraceTag(1052685u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: The app web exists, and must be removed.");
			string appInstallationProperty2 = GetAppInstallationProperty("containerWebId");
			if (!string.IsNullOrEmpty(appInstallationProperty2))
			{
				Guid guid = Guid.Parse(appInstallationProperty2);
				foreach (SPRecycleBinItem item in sPSite.RecycleBin)
				{
					if (item.ItemType == SPRecycleBinItemType.Web && item.WebId == guid)
					{
						item.Delete();
						ULS.SendTraceTag(6154259u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleted a recycled app web with id {0} for app instance {1} on site {2}", guid, base.AppInstanceId, base.SiteId);
						return new BooleanTaskSuccess(s: true);
					}
				}
				ULS.SendTraceTag(6154260u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleting an installed app web with id {0} for app instance {1} on site {2}", guid, base.AppInstanceId, base.SiteId);
				return EndTaskDeleteWeb(sPSite, guid, isRollBack: true);
			}
			string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, appInstallationProperty, expectNotExists: true);
			if (installWebChildWebUrl == null)
			{
				return new BooleanTaskSuccess(s: true);
			}
			ULS.SendTraceTag(6154261u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleting the app web after a failed install with url {0} for app instance {1} on site {2}", installWebChildWebUrl, base.AppInstanceId, base.SiteId);
			return EndTaskDeleteWeb(sPSite, installWebChildWebUrl, isRollBack: true);
		}
	}

	public override TaskSuccess Recycle()
	{
		string appInstallationProperty = GetAppInstallationProperty("containerWebName");
		if (appInstallationProperty == null)
		{
			ULS.SendTraceTag(4216022u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Recycle: Recycle is not needed; the app web was not created.");
			return new BooleanTaskSuccess(s: true);
		}
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		PopErrorFromContext();
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		using (sPSite)
		{
			string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, appInstallationProperty, expectNotExists: true);
			if (installWebChildWebUrl == null)
			{
				return new BooleanTaskSuccess(s: true);
			}
			SPWeb sPWeb = sPSite.OpenWeb(installWebChildWebUrl);
			if (sPWeb.Exists)
			{
				sPWeb.Recycle(forceAppWeb: true);
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RestoreFromRecycleBin()
	{
		string appInstallationProperty = GetAppInstallationProperty("containerWebId");
		if (appInstallationProperty == null)
		{
			ULS.SendTraceTag(4216023u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Recycle: Recycle is not needed; the app web was not created.");
			return new BooleanTaskSuccess(s: true);
		}
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		PopErrorFromContext();
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		using (sPSite)
		{
			Guid guid = Guid.Parse(appInstallationProperty);
			foreach (SPRecycleBinItem item in sPSite.RecycleBin)
			{
				if (item.ItemType == SPRecycleBinItemType.Web && item.WebId == guid)
				{
					item.Restore();
					break;
				}
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	internal TaskSuccess EndTaskDeleteWeb(SPSite installSite, string url, bool isRollBack)
	{
		ULS.SendTraceTag(1052686u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting web at url {0}", url);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb")))
		{
			try
			{
				using SPWeb containerWeb = installSite.OpenWeb(url);
				return EndTaskDeleteWeb(installSite, containerWeb, isRollBack);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6322145u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {2}; no web exists with url {3}.", base.DatabaseTaskId, base.JobId, base.AppInstanceId, url);
				return new BooleanTaskSuccess(s: true);
			}
		}
	}

	internal TaskSuccess EndTaskDeleteWeb(SPSite installSite, Guid containerWebId, bool isRollBack)
	{
		ULS.SendTraceTag(6154262u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting web with id {0}", containerWebId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb")))
		{
			try
			{
				using SPWeb containerWeb = installSite.OpenWeb(containerWebId);
				return EndTaskDeleteWeb(installSite, containerWeb, isRollBack);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6154263u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with id {2}.", base.DatabaseTaskId, base.JobId, containerWebId, base.AppInstanceId);
				return new BooleanTaskSuccess(s: true);
			}
		}
	}

	private TaskSuccess EndTaskDeleteWeb(SPSite installSite, SPWeb containerWeb, bool isRollBack)
	{
		PushContentDBErrorToContext();
		if (!containerWeb.Exists)
		{
			ULS.SendTraceTag(140707u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with id {2}.", base.DatabaseTaskId, base.JobId, containerWeb.ID, base.AppInstanceId);
			PopErrorFromContext();
			return new BooleanTaskSuccess(s: true);
		}
		if (isRollBack)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deactivating Features")))
			{
				foreach (SPFeature item in (IEnumerable<SPFeature>)containerWeb.Features)
				{
					PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Deactivation");
					item.Deactivate(installSite, containerWeb, fForce: true);
					PopErrorFromContext();
				}
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting Web")))
		{
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_WebDeletion");
			containerWeb.Delete(forceAppWeb: true);
			PopErrorFromContext();
		}
		SPSite sPSite = SPSite.TryGetSiteById(installSite.ID);
		if (sPSite == null)
		{
			ULS.SendTraceTag(2409281u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Could not find site immediately after deleting the web ... rare, but probably ok");
			PopErrorFromContext();
			return new BooleanTaskSuccess(s: true);
		}
		TaskSuccess taskSuccess = null;
		using (sPSite)
		{
			using SPWeb sPWeb = sPSite.OpenWeb(containerWeb.ID);
			if (sPWeb.Exists)
			{
				ULS.SendTraceTag(2409282u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Delete did not actually delete the web; failing the Task.");
				taskSuccess = new BooleanTaskSuccess(s: false);
				taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, GetType(), "AppLifecycleError_Unknown");
			}
			else
			{
				ULS.SendTraceTag(2409283u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: The Web was successfully deleted.");
				taskSuccess = new BooleanTaskSuccess(s: true);
			}
		}
		PopErrorFromContext();
		return taskSuccess;
	}

	private string GetInstallWebChildWebUrl(SPSite installSite, string containerWebName)
	{
		return GetInstallWebChildWebUrl(installSite, containerWebName, expectNotExists: false);
	}

	internal string GetInstallWebChildWebUrl(SPSite installSite, string containerWebName, bool expectNotExists)
	{
		ULS.SendTraceTag(1052690u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Getting child web url for name {0}.", containerWebName);
		SPWeb sPWeb = null;
		try
		{
			sPWeb = installSite.OpenWeb(base.WebId);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(2242702u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Web with Id '{0}' is not found.", base.WebId);
			if (expectNotExists)
			{
				return null;
			}
			throw;
		}
		using (sPWeb)
		{
			string text = sPWeb.ServerRelativeUrl;
			if (!text.Equals("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			text += containerWebName;
			ULS.SendTraceTag(1052691u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Getting child web url for name {0}; found url {1}", containerWebName, text);
			return text;
		}
	}

	private static string GetCopyName(string name)
	{
		return name + "_Copy";
	}

	public override TaskSuccess SetReadOnly()
	{
		ULS.SendTraceTag(1052692u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: SetReadOnly: Setting the App Web read-only");
		string appInstallationProperty = GetAppInstallationProperty("containerWebName");
		ULS.SendTraceTag(2479389u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: SetReadOnly: found containerweb {0}", appInstallationProperty);
		PushContentDBErrorToContext();
		using SPSite sPSite = new SPSite(base.SiteId);
		string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, appInstallationProperty);
		using SPWeb sPWeb = sPSite.OpenWeb(installWebChildWebUrl);
		SprocWrappers.SetAppWebReadOnlyStatus(TaskContext.Current.Session, sPSite.ID, sPWeb.ID, newStatus: true);
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		ULS.SendTraceTag(1052693u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
		string appInstallationProperty = GetAppInstallationProperty("containerWebName");
		ULS.SendTraceTag(2479390u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UnSetReadOnly: found containerweb {0}", appInstallationProperty);
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		using (sPSite)
		{
			string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, appInstallationProperty);
			using SPWeb sPWeb = sPSite.OpenWeb(installWebChildWebUrl);
			SprocWrappers.SetAppWebReadOnlyStatus(TaskContext.Current.Session, sPSite.ID, sPWeb.ID, newStatus: false);
			PopErrorFromContext();
			return new BooleanTaskSuccess(s: true);
		}
	}

	private TaskSuccess DeleteCopyWebIfExists()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: DeleteCopyWebIfExists")))
		{
			ULS.SendTraceTag(1052701u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: DeleteCopyWebIfExists: Will delete the copy web if it exists");
			string appInstallationProperty = GetAppInstallationProperty("containerWebName");
			string copyName = GetCopyName(appInstallationProperty);
			using SPSite installSite = new SPSite(base.SiteId);
			string installWebChildWebUrl = GetInstallWebChildWebUrl(installSite, copyName);
			return EndTaskDeleteWeb(installSite, installWebChildWebUrl, isRollBack: false);
		}
	}

	public override TaskSuccess UpgradeOriginal()
	{
		ULS.SendTraceTag(2115600u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Will upgrade the original web");
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			UpgradeHelper upgradeHelper = new UpgradeHelper(this);
			if (upgradeHelper.UseLogicOnlyUpgrade)
			{
				upgradeHelper.UpgradeOriginalWeb(sPSite);
			}
			else
			{
				try
				{
					Guid containerWebIdFromAppInstallationProperties = GetContainerWebIdFromAppInstallationProperties();
					using SPWeb web = sPSite.OpenWeb(containerWebIdFromAppInstallationProperties);
					UpgradeWeb(web);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5845006u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Failed to upgrade the app web with exception {0}", ex);
					throw;
				}
			}
		}
		PopErrorFromContext();
		ULS.SendTraceTag(2115601u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Upgraded the original web");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeOriginalRollback()
	{
		ULS.SendTraceTag(2115602u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Will roll back the upgraded original web by deleting it");
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			string appInstallationProperty = GetAppInstallationProperty("containerWebName");
			Guid containerWebIdFromAppInstallationProperties = GetContainerWebIdFromAppInstallationProperties();
			UpgradeHelper upgradeHelper = new UpgradeHelper(this);
			if (upgradeHelper.UseLogicOnlyUpgrade)
			{
				using SPWeb containerWeb = sPSite.OpenWeb(containerWebIdFromAppInstallationProperties);
				upgradeHelper.RestoreOriginalWeb(sPSite, containerWeb, appInstallationProperty, containerWebIdFromAppInstallationProperties);
			}
			else
			{
				try
				{
					using SPWeb sPWeb = sPSite.OpenWeb(containerWebIdFromAppInstallationProperties);
					if (sPWeb.Exists && !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
					{
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Deactivating Features")))
						{
							foreach (SPFeature item in (IEnumerable<SPFeature>)sPWeb.Features)
							{
								PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Deactivation");
								item.Deactivate(sPSite, sPWeb, fForce: true);
								PopErrorFromContext();
							}
						}
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Deleting web")))
						{
							PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_WebDeletion");
							sPWeb.Delete(forceAppWeb: true);
							PopErrorFromContext();
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6587599u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Nothing to cleanup in task {0} in job {1} for instance {2}; no app web exists with id {3}.", base.DatabaseTaskId, base.JobId, base.AppInstanceId, containerWebIdFromAppInstallationProperties);
				}
				if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
				{
					using SPWeb parent = sPSite.OpenWeb(base.WebId);
					using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Restoring web")))
					{
						RestoreWeb(parent, appInstallationProperty, preserveIds: true, doWebRename: true);
					}
				}
			}
		}
		PopErrorFromContext();
		ULS.SendTraceTag(2115603u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Rolled back the original web");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateBackup()
	{
		ULS.SendTraceTag(2115604u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Starting CreateCopy");
		string appInstallationProperty = GetAppInstallationProperty("containerWebName");
		ULS.SendTraceTag(2115605u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: CreateCopy found containerweb {0}", appInstallationProperty);
		PushContentDBErrorToContext();
		List<string> appWebFiles = null;
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			UpgradeHelper upgradeHelper = new UpgradeHelper(this);
			bool flag = upgradeHelper.CheckForLogicUpgradeByInstallingNewSolution(sPSite, out appWebFiles);
			if (flag)
			{
				SPUserEngagement.WriteLog("AppLifeCycleCreateBackupLogicUpgrade");
				ULS.SendTraceTag(3768909u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Using logic upgrade.");
				upgradeHelper.CloneFeaturesForLogicUpgrade(sPSite);
			}
			else
			{
				SPUserEngagement.WriteLog("AppLifeCycleCreateBackupFullUpgrade");
				ULS.SendTraceTag(3768910u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Using full upgrade.");
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
				{
					return new BooleanTaskSuccess(s: true);
				}
			}
			try
			{
				using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
				temporaryDirectory.EnsureDirectoryExists();
				string text = temporaryDirectory.FullPath + "\\app.backup";
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Exporting Web")))
				{
					string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, appInstallationProperty);
					using SPWeb sPWeb = sPSite.OpenWeb(installWebChildWebUrl);
					PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
					if (flag)
					{
						upgradeHelper.ExportToFile(text, sPWeb, appWebFiles);
					}
					else
					{
						SPAppWebBackup sPAppWebBackup = new SPAppWebBackup(sPWeb);
						sPAppWebBackup.ExportToFile(text);
					}
					PopErrorFromContext();
				}
				int num = Directory.GetFiles(temporaryDirectory.FullPath).Count();
				ULS.SendTraceTag(2230032u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Exported {0} files", num);
				SetAppInstallationProperty("BackupFileCount", num.ToString(CultureInfo.InvariantCulture));
				string text2 = "AppUpgradeBackup" + Guid.NewGuid().ToString() + ".backup";
				SetAppInstallationProperty("BackupFileName", text2);
				string[] fileNames = GetFileNames(text2, num);
				int num2 = 0;
				string path = text;
				while (num2 < num)
				{
					PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
					using (Stream s = File.OpenRead(path))
					{
						SaveStreamToStorage(SPResourcePath.FromNonCanonicalUrl(fileNames[num2]), s, sPSite);
						num2++;
						path = CombineSuffix(text, num2);
					}
					PopErrorFromContext();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5845007u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: CreateBackup: PRIME backup failed with exception {0}", ex);
				throw;
			}
		}
		PopErrorFromContext();
		ULS.SendTraceTag(2115606u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Finished CreateCopy");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateBackupRollback()
	{
		UpgradeHelper upgradeHelper = new UpgradeHelper(this);
		upgradeHelper.CleanupNonActiveSolutions();
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
		{
			return new BooleanTaskSuccess(s: true);
		}
		string appInstallationProperty = GetAppInstallationProperty("BackupFileCount");
		string appInstallationProperty2 = GetAppInstallationProperty("BackupFileName");
		if (appInstallationProperty == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		if (appInstallationProperty2 == null)
		{
			SetAppInstallationProperty("BackupFileCount", null);
			return new BooleanTaskSuccess(s: true);
		}
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
		using (SPSite site = new SPSite(base.SiteId))
		{
			int totalFileCount = int.Parse(appInstallationProperty, CultureInfo.InvariantCulture);
			string[] fileNames = GetFileNames(appInstallationProperty2, totalFileCount);
			foreach (string key in fileNames)
			{
				DeleteStreamFromStorageIfExists(key, site);
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	private static string[] GetFileNames(string baseFileName, int totalFileCount)
	{
		List<string> list = new List<string>();
		int num = 0;
		string item = baseFileName;
		while (num < totalFileCount)
		{
			list.Add(item);
			num++;
			item = CombineSuffix(baseFileName, num);
		}
		return list.ToArray();
	}

	private static string CombineSuffix(string baseFileName, int suffix)
	{
		string[] array = baseFileName.Split('.');
		array.Count();
		return array[0] + suffix + "." + array[1];
	}

	private static void SaveStreamToStorage(SPResourcePath key, Stream s, SPSite site)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: SaveStreamToStorage")))
		{
			SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
			SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
			sPFileCollectionAddParameters.Overwrite = false;
			sPFileCollectionAddParameters.CheckInComment = string.Empty;
			sPFileCollectionAddParameters.CheckRequiredFields = false;
			catalog.RootFolder.Files.Add(key, s, sPFileCollectionAddParameters);
		}
	}

	private static void DeleteStreamFromStorageIfExists(string key, SPSite site)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: DeleteStreamFromStorageIfExists")))
		{
			SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
			SPFileCollection files = catalog.RootFolder.Files;
			files.GetFileByUrlNoThrow(key)?.Delete();
		}
	}

	private static Stream TryGetStreamFromStorage(string key, SPSite site)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: TryGetStreamFromStorage")))
		{
			SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
			return catalog.RootFolder.Files.GetFileByUrlNoThrow(key)?.OpenBinaryStream();
		}
	}

	public override TaskSuccess RestoreFromBackupAndUpgradeAndRemove()
	{
		ULS.SendTraceTag(5845008u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemove starting.");
		UpgradeHelper upgradeHelper = new UpgradeHelper(this);
		if (upgradeHelper.UseLogicOnlyUpgrade)
		{
			return new BooleanTaskSuccess(s: true);
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
		{
			return new BooleanTaskSuccess(s: true);
		}
		try
		{
			PushContentDBErrorToContext();
			using (SPSite sPSite = new SPSite(base.SiteId))
			{
				using SPWeb parent = sPSite.OpenWeb(base.WebId);
				string appInstallationProperty = GetAppInstallationProperty("containerWebName");
				string copyName = GetCopyName(appInstallationProperty);
				RestoreWeb(parent, copyName, preserveIds: false, doWebRename: true);
				string installWebChildWebUrl = GetInstallWebChildWebUrl(sPSite, copyName);
				using SPWeb web = sPSite.OpenWeb(installWebChildWebUrl);
				UpgradeWeb(web);
			}
			PopErrorFromContext();
			return DeleteCopyWebIfExists();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5845009u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemove failed with exception {0}.", ex);
			throw;
		}
	}

	internal void RestoreWeb(SPWeb parent, string webName, bool preserveIds, bool doWebRename)
	{
		SPSite site = parent.Site;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: RestoreWeb")))
		{
			string appInstallationProperty = GetAppInstallationProperty("BackupFileName");
			string appInstallationProperty2 = GetAppInstallationProperty("BackupFileCount");
			int totalFileCount = int.Parse(appInstallationProperty2, CultureInfo.InvariantCulture);
			string[] fileNames = GetFileNames(appInstallationProperty, totalFileCount);
			PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				string[] array = fileNames;
				foreach (string text in array)
				{
					using Stream stream = TryGetStreamFromStorage(text, site);
					if (stream == null)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SnapshotMissing"));
					}
					string path = temporaryDirectory.FullPath + "\\" + text;
					using Stream stream2 = File.OpenWrite(path);
					stream.CopyTo(stream2);
					stream2.Flush();
				}
				SPAppWebBackup.ImportFromFile(site, parent, webName, temporaryDirectory.FullPath, appInstallationProperty, preserveIds, doWebRename);
			}
			PopErrorFromContext();
			PushContentDBErrorToContext();
			string installWebChildWebUrl = GetInstallWebChildWebUrl(site, webName);
			SPWeb web = site.OpenWeb(installWebChildWebUrl);
			if (doWebRename)
			{
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(parent, base.AppInstanceId);
				GrantPermissions(web, appInstance);
			}
			PopErrorFromContext();
		}
	}

	private void UpgradeWeb(SPWeb web)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeWeb")))
		{
			using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
			SPUserCodeSolutionAppPart userCodePartFromPartCollection = GetUserCodePartFromPartCollection(sPAppPackage.AppParts);
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Upgrade");
			SPUserSolution solution = AddOrUpgradeSolution(web, userCodePartFromPartCollection.UserCodeSolutionPackage, isUpgrade: true);
			ActivateSolution(web, solution);
			PopErrorFromContext();
		}
	}

	public override TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback()
	{
		ULS.SendTraceTag(5845010u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemoveRollback starting.");
		UpgradeHelper upgradeHelper = new UpgradeHelper(this);
		if (upgradeHelper.UseLogicOnlyUpgrade)
		{
			return new BooleanTaskSuccess(s: true);
		}
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
		{
			return new BooleanTaskSuccess(s: true);
		}
		return DeleteCopyWebIfExists();
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(1401566u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", TaskContext.Current.ToString());
		throw new NotImplementedException();
	}

	public override TaskSuccess RollbackRestore()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public void FinalDeploy()
	{
		Fixup();
	}

	public void FinalRollback()
	{
	}

	private void Fixup()
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
			string appInstallationProperty = GetAppInstallationProperty("containerWebName");
			string strUrl = SPUrlUtility.CombineUrl(sPWeb.ServerRelativeUrl, appInstallationProperty);
			using SPWeb web = sPSite.OpenWeb(strUrl);
			try
			{
				string appInstallationProperty2 = GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
				if (!string.IsNullOrEmpty(appInstallationProperty2))
				{
					string databaseConnectionString = GetDatabaseConnectionString();
					ULS.SendTraceTag(1667102u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Fixup: Fixing up the SQL Azure Db connection properties in the BDC model provisioned for App instance {0}.", base.AppInstanceId);
					SqlAzureBdcConnectionUtility.FixupBdcModelWithSqlAzureConnectionProperties(base.AppInstanceId, web, databaseConnectionString, appInstallationProperty2);
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(910784u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: Fixup:  Failed to complete the fixup. Exception: {0} {1}", ex, TaskContext.Current.ToString());
				throw;
			}
		}
		PopErrorFromContext();
	}

	private string GetDatabaseConnectionString()
	{
		string appInstallationProperty = GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
		string appInstallationProperty2 = GetAppInstallationProperty("DbName");
		Guid serverReferenceId = Guid.Parse(GetAppInstallationProperty("ServerReferenceId"));
		return SPDatabaseDeploymentGroup.GetConnectionStringForApp(appInstallationProperty, base.SiteId, appInstallationProperty2, serverReferenceId);
	}

	internal Guid GetContainerWebIdFromAppInstallationProperties()
	{
		string appInstallationProperty = GetAppInstallationProperty("containerWebId");
		return new Guid(appInstallationProperty);
	}

	public Dictionary<string, ITokenValue> GetTokens()
	{
		Dictionary<string, ITokenValue> dictionary = new Dictionary<string, ITokenValue>();
		Guid containerWebIdFromAppInstallationProperties = GetContainerWebIdFromAppInstallationProperties();
		ULS.SendTraceTag(1052743u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: GetTokens: Adding token ~appWebId = {0}", containerWebIdFromAppInstallationProperties);
		dictionary.Add("appWebUrl", new WebIdTokenValue(containerWebIdFromAppInstallationProperties));
		return dictionary;
	}

	public void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId)
	{
		SetAppInstallationProperty("DatabaseCredentialsTargetAppId", sssTargetAppId);
		SetAppInstallationProperty("DbName", databaseName);
		SetAppInstallationProperty("ServerReferenceId", serverReferenceId.ToString());
	}

	public Guid GetSearchConfigWebId()
	{
		return GetContainerWebIdFromAppInstallationProperties();
	}
}
