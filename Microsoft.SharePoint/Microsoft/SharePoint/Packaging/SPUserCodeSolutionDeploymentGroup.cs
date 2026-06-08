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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DB1 RID: 7601
	[UrlSource]
	internal sealed class SPUserCodeSolutionDeploymentGroup : SPBackupUpgradeAppDeploymentGroup, IConnectionStringDestination, IFinalDeploy, ITokenSource, ISearchConfigSource
	{
		// Token: 0x06012CA5 RID: 76965 RVA: 0x00733650 File Offset: 0x00731850
		public SPUserCodeSolutionDeploymentGroup()
		{
		}

		// Token: 0x06012CA6 RID: 76966 RVA: 0x00733658 File Offset: 0x00731858
		private static SPUserCodeSolutionAppPart GetUserCodePartFromPartCollection(IEnumerable<SPAppPart> appParts)
		{
			SPUserCodeSolutionAppPart spuserCodeSolutionAppPart3;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: GetUserCodePartFromPartCollection", new object[0])))
			{
				ULS.SendTraceTag(1050846U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetUserCodePartFromPartCollection: Looking for user code part in collection");
				SPUserCodeSolutionAppPart spuserCodeSolutionAppPart = null;
				foreach (SPAppPart spappPart in appParts)
				{
					SPUserCodeSolutionAppPart spuserCodeSolutionAppPart2 = spappPart as SPUserCodeSolutionAppPart;
					if (spuserCodeSolutionAppPart2 != null)
					{
						spuserCodeSolutionAppPart = spuserCodeSolutionAppPart2;
					}
				}
				spuserCodeSolutionAppPart3 = spuserCodeSolutionAppPart;
			}
			return spuserCodeSolutionAppPart3;
		}

		// Token: 0x06012CA7 RID: 76967 RVA: 0x007336FC File Offset: 0x007318FC
		internal SPUserCodeSolutionDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPUserCodeSolutionDeploymentGroupTaskData())
		{
			if (appParts.Count<SPAppPart>() != 1)
			{
				throw new ArgumentOutOfRangeException("appParts");
			}
		}

		// Token: 0x06012CA8 RID: 76968 RVA: 0x00733720 File Offset: 0x00731920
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

		// Token: 0x06012CA9 RID: 76969 RVA: 0x0073376C File Offset: 0x0073196C
		public override TaskSuccess Deploy()
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				if (!SPUtility.CanInstallAppsInSite(spsite))
				{
					base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_AppsDisabled");
					SPUtility.ThrowSPExceptionWithTraceTag(1872903U, ULSCat.msoulscat_WSS_AppDeployment, "GenericAppsCannotBeInstalledFailureDuringAppDeployment", new object[0]);
				}
				spsite.EnsureAppSiteDomainPrefix(false);
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					ULS.SendTraceTag(1050850U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Deploying user code solution deployment group under target web {0}", new object[] { spweb.Url });
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, base.AppInstanceId);
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
					{
						string containerWebName = SPUserCodeSolutionDeploymentGroup.GetContainerWebName(spappPackage, spweb);
						ULS.SendTraceTag(1052672U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Creating container web at {0}", new object[] { containerWebName });
						base.SetAppInstallationProperty("containerWebName", containerWebName);
						uint num;
						if (!appInstance.InstallationLocaleSettings.TryFindFallbackLanguage(spsite.CompatibilityLevel, out num))
						{
							base.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_UserCode_AppWebLanguageCannotBeDetermined");
							SPUtility.ThrowSPExceptionWithTraceTag(2470626U, ULSCat.msoulscat_WSS_AppDeployment, "AppLifecycleError_UserCode_AppWebLanguageCannotBeDetermined", new object[0]);
						}
						string text = null;
						string text2;
						if (string.IsNullOrWhiteSpace(spappPackage.AppManifest.TitleToken))
						{
							text2 = spappPackage.AppManifest.Title;
						}
						else
						{
							text2 = spappPackage.AppManifest.FindResourceEntry(spappPackage.AppManifest.TitleToken, (int)num);
						}
						SPUserSolution spuserSolution;
						using (SPWeb spweb2 = spweb.Webs.Add(containerWebName, text2, null, num, text, false, false, base.AppInstanceId))
						{
							if (spappPackage.AppManifest.SupportedLanguages.Count == 0)
							{
								spweb2.RegionalSettings = spweb.RegionalSettings;
								spweb2.Update();
							}
							else if (num != (uint)appInstance.InstallationLocaleSettings.LocaleId)
							{
								spweb2.RegionalSettings.LocaleId = (uint)appInstance.InstallationLocaleSettings.LocaleId;
								spweb2.Update();
							}
							SPUserCodeSolutionAppPart userCodePartFromPartCollection = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts);
							ULS.SendTraceTag(1052673U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Adding solution to container web at {0}", new object[] { containerWebName });
							spuserSolution = SPUserCodeSolutionDeploymentGroup.AddOrUpgradeSolution(spweb2, userCodePartFromPartCollection.UserCodeSolutionPackage, false);
							string text3 = spappPackage.AppManifest.WebTemplateId;
							if (text3 == null)
							{
								text3 = "APP#0";
							}
							spweb2.ExcludeFromOfflineClient = true;
							spweb2.ThemedCssFolderUrl = spweb.ThemedCssFolderUrl;
							spweb2.Update();
							base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Activation");
							SPUserCodeSolutionDeploymentGroup.ActivateWebTemplateFeaturesInSolution(spweb2, spuserSolution);
							base.PopErrorFromContext();
							ULS.SendTraceTag(1052674U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Applying web template to web at {0}", new object[] { containerWebName });
							base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Template");
							SPUserCodeSolutionDeploymentGroup.FindAndApplyWebTemplate(spweb2, num, text3);
							base.PopErrorFromContext();
						}
						using (SPWeb spweb3 = spweb.Webs[containerWebName])
						{
							base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Activation");
							SPUserCodeSolutionDeploymentGroup.ActivateSolution(spweb3, spuserSolution);
							base.PopErrorFromContext();
							SPAppInstance.SetAppWebById(spweb3.ID, base.SiteId, base.AppInstanceId);
							base.SetAppInstallationProperty("containerWebId", spweb3.ID.ToString());
							SPUserCodeSolutionDeploymentGroup.GrantPermissions(spweb3, appInstance);
							if (!SPKillSwitch.IsActivated(SPUtility.LoggingForAppWebDNSEntriesKillSwitch, "03/05/2018", "Log more info when creating app web dns entries"))
							{
								ULS.SendTraceTag(36475489U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Not registering cloud DNS entry");
							}
							ULS.SendTraceTag(1052675U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Deploy: Completed deploying user code solution deployment group under target web {0}", new object[] { spweb.Url });
						}
					}
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CAA RID: 76970 RVA: 0x00733BA0 File Offset: 0x00731DA0
		private static string GetContainerWebName(SPAppPackage package, SPWeb parentWeb)
		{
			string name = package.AppManifest.Name;
			if (name == null)
			{
				return Guid.NewGuid().ToString();
			}
			return SPUserCodeSolutionDeploymentGroup.GetNextUntakenName(name, parentWeb);
		}

		// Token: 0x06012CAB RID: 76971 RVA: 0x00733BD8 File Offset: 0x00731DD8
		private static string GetNextUntakenName(string name, SPWeb parentWeb)
		{
			SPWebCollection webs = parentWeb.Webs;
			ICollection<string> collection = new List<string>();
			foreach (object obj in webs)
			{
				SPWeb spweb = (SPWeb)obj;
				collection.Add(spweb.Name);
			}
			SPFolderCollection subFolders = parentWeb.RootFolder.SubFolders;
			foreach (object obj2 in subFolders)
			{
				SPFolder spfolder = (SPFolder)obj2;
				collection.Add(spfolder.Path.DecodedUrl);
			}
			SPFileCollection files = parentWeb.RootFolder.Files;
			foreach (object obj3 in files)
			{
				SPFile spfile = (SPFile)obj3;
				collection.Add(spfile.Path.DecodedUrl);
			}
			string text = name;
			int num = 2;
			for (;;)
			{
				bool flag = false;
				foreach (string text2 in collection)
				{
					if (SPUtility.StsCompareStrings(text, text2))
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

		// Token: 0x06012CAC RID: 76972 RVA: 0x00733D78 File Offset: 0x00731F78
		private static void GrantPermissions(SPWeb web, SPAppInstance instance)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: GrantPermissions", new object[0])))
			{
				SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(instance.AppPrincipalId);
				SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(web);
				spappPrincipalPermissionsManager.AddAppPrincipalToWeb(spappPrincipalInfo, new SPAppPrincipalPermission(SPAppPrincipalPermissionKind.FullControl));
			}
		}

		// Token: 0x06012CAD RID: 76973 RVA: 0x00733DDC File Offset: 0x00731FDC
		private static List<SPListTemplateElement> GetListTemplates(SPUserSolutionCollection collection, SPUserSolution solution)
		{
			List<SPListTemplateElement> list = new List<SPListTemplateElement>();
			foreach (SPFeatureDefinition spfeatureDefinition in collection.GetFeatureDefinitionsInSolution(solution))
			{
				foreach (object obj in ((IEnumerable)spfeatureDefinition.GetElementDefinitions(CultureInfo.InvariantCulture)))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					SPListTemplateElement splistTemplateElement = spelementDefinition as SPListTemplateElement;
					if (splistTemplateElement != null)
					{
						list.Add(splistTemplateElement);
					}
				}
			}
			return list;
		}

		// Token: 0x06012CAE RID: 76974 RVA: 0x00733E90 File Offset: 0x00732090
		private static void ConfirmSubset(List<SPListTemplateElement> potentialSubset, List<SPListTemplateElement> potentialSuperset)
		{
			foreach (SPListTemplateElement splistTemplateElement in potentialSubset)
			{
				bool flag = false;
				foreach (SPListTemplateElement splistTemplateElement2 in potentialSuperset)
				{
					if (SPUserCodeSolutionDeploymentGroup.EquivalentListTemplates(splistTemplateElement, splistTemplateElement2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(2883790U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "List template '{0}' was not found in the upgraded app. List templates cannot be removed during an app upgrade.", new object[] { splistTemplateElement.Name });
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotRemoveListTemplates", new object[0]), new object[] { splistTemplateElement.Name }));
				}
			}
		}

		// Token: 0x06012CAF RID: 76975 RVA: 0x00733F8C File Offset: 0x0073218C
		private static bool EquivalentListTemplates(SPListTemplateElement a, SPListTemplateElement b)
		{
			return a.Id == b.Id && a.Name == b.Name && a.FeatureDefinition.Id == b.FeatureDefinition.Id;
		}

		// Token: 0x06012CB0 RID: 76976 RVA: 0x00733FDC File Offset: 0x007321DC
		private static SPUserSolution AddOrUpgradeSolution(SPWeb web, SPUserCodeSolutionPackage solution, bool isUpgrade)
		{
			SPUserSolution spuserSolution3;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: AddOrUpgradeSolution: webId '{0}', solutionId '{1}'", new object[] { web.ID, solution.SolutionId })))
			{
				SPUserSolutionCollection solutions = web.Solutions;
				SPUserSolution spuserSolution2;
				if (isUpgrade)
				{
					SPUserSolution spuserSolution = solutions[solution.SolutionId];
					if (spuserSolution == null)
					{
						SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPUserCodeSolutionDeploymentGroup), "AppLifecycleError_UserCode_Upgrade");
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SolutionIdCannotChangeDuringUpgrade", new object[0]));
					}
					List<SPListTemplateElement> listTemplates = SPUserCodeSolutionDeploymentGroup.GetListTemplates(solutions, spuserSolution);
					spuserSolution2 = solutions.Add(solution);
					web.FlushFeatureDefinitions();
					List<SPListTemplateElement> listTemplates2 = SPUserCodeSolutionDeploymentGroup.GetListTemplates(solutions, spuserSolution2);
					SPUserCodeSolutionDeploymentGroup.ConfirmSubset(listTemplates, listTemplates2);
				}
				else
				{
					spuserSolution2 = solutions.Add(solution);
				}
				ULS.SendTraceTag(1052676U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: AddOrUpgradeSolution: Added solution");
				spuserSolution3 = spuserSolution2;
			}
			return spuserSolution3;
		}

		// Token: 0x06012CB1 RID: 76977 RVA: 0x007340DC File Offset: 0x007322DC
		private static void ActivateSolution(SPWeb web, SPUserSolution solution)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: ActivateSolution: webId '{0}', solutionId '{1}'", new object[] { web.ID, solution.SolutionId })))
			{
				SPUserSolutionCollection solutions = web.Solutions;
				solutions.EnsureWebFeaturesActivated(solution);
				ULS.SendTraceTag(2369730U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: ActivateSolution: Activated solution");
			}
		}

		// Token: 0x06012CB2 RID: 76978 RVA: 0x00734164 File Offset: 0x00732364
		private static void ActivateWebTemplateFeaturesInSolution(SPWeb web, SPUserSolution solution)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: webId '{0}', solutionId '{1}'", new object[] { web.ID, solution.SolutionId })))
			{
				SPUserSolutionCollection solutions = web.Solutions;
				foreach (SPFeatureDefinition spfeatureDefinition in solutions.GetFeatureDefinitionsInSolution(solution))
				{
					bool flag = false;
					foreach (object obj in ((IEnumerable)spfeatureDefinition.GetElementDefinitions(CultureInfo.InvariantCulture)))
					{
						SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
						if (spelementDefinition.ElementType.Equals("WebTemplate", StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(2369731U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Activating {0} because it contained a web template", new object[] { spfeatureDefinition.FeatureId });
						web.Features.Add(spfeatureDefinition.FeatureId, false, SPFeatureDefinitionScope.Web);
					}
					else
					{
						ULS.SendTraceTag(2369732U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Not activating {0} because it did not contain a web template", new object[] { spfeatureDefinition.FeatureId });
					}
				}
				ULS.SendTraceTag(2369733U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: ActivateWebTemplateFeaturesInSolution: Finished activating web template features");
			}
		}

		// Token: 0x06012CB3 RID: 76979 RVA: 0x00734330 File Offset: 0x00732530
		private static void FindAndApplyWebTemplate(SPWeb containerWeb, uint lcid, string appTemplateName)
		{
			ULS.SendTraceTag(1052678U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "UserCodeSolutionDeploymentGroup: Trying to apply template with name {0}", new object[] { appTemplateName });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate - webId '{0}', lcid '{1}'", new object[] { containerWeb.ID, lcid })))
			{
				SPWebTemplateCollection webSolutionSpecifiedWebTemplates = containerWeb.GetWebSolutionSpecifiedWebTemplates(lcid);
				if (!SPUserCodeSolutionDeploymentGroup.TryApplyWebTemplate(containerWeb, webSolutionSpecifiedWebTemplates, appTemplateName))
				{
					ULS.SendTraceTag(1052679U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate: Did not find template with name {0} in web solutions", new object[] { appTemplateName });
					SPWebTemplateCollection availableWebTemplates = containerWeb.GetAvailableWebTemplates(lcid);
					if (!SPUserCodeSolutionDeploymentGroup.TryApplyWebTemplate(containerWeb, availableWebTemplates, appTemplateName))
					{
						ULS.SendTraceTag(1052680U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: FindAndApplyWebTemplate: Did not find template with name {0} in site/farm solutions", new object[] { appTemplateName });
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SpecifiedTemplateNotFound", new object[0]), new object[] { appTemplateName }));
					}
				}
			}
		}

		// Token: 0x06012CB4 RID: 76980 RVA: 0x00734464 File Offset: 0x00732664
		private static bool TryApplyWebTemplate(SPWeb applyToWeb, SPWebTemplateCollection templateCollection, string templateName)
		{
			bool flag;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: applyToWeb '{0}', templateName '{1}'", new object[] { applyToWeb.ID, templateName })))
			{
				foreach (object obj in templateCollection)
				{
					SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
					if (spwebTemplate.Name.Equals(templateName, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1052682U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: Applying template {0}", new object[] { spwebTemplate.Name });
						applyToWeb.ApplyWebTemplate(spwebTemplate);
						ULS.SendTraceTag(1052683U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: TryApplyWebTemplate: Applied template {0}", new object[] { spwebTemplate.Name });
						applyToWeb.ClearFeatures();
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06012CB5 RID: 76981 RVA: 0x0073457C File Offset: 0x0073277C
		public override TaskSuccess Rollback()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
			if (appInstallationProperty == null)
			{
				ULS.SendTraceTag(1052684U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Rollback is not needed; the app web was not created.");
				return new BooleanTaskSuccess(true);
			}
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			base.PopErrorFromContext();
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			TaskSuccess taskSuccess;
			using (spsite)
			{
				ULS.SendTraceTag(1052685U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: The app web exists, and must be removed.");
				string appInstallationProperty2 = base.GetAppInstallationProperty("containerWebId");
				if (!string.IsNullOrEmpty(appInstallationProperty2))
				{
					Guid guid = Guid.Parse(appInstallationProperty2);
					foreach (object obj in spsite.RecycleBin)
					{
						SPRecycleBinItem sprecycleBinItem = (SPRecycleBinItem)obj;
						if (sprecycleBinItem.ItemType == SPRecycleBinItemType.Web && sprecycleBinItem.WebId == guid)
						{
							sprecycleBinItem.Delete();
							ULS.SendTraceTag(6154259U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleted a recycled app web with id {0} for app instance {1} on site {2}", new object[] { guid, base.AppInstanceId, base.SiteId });
							return new BooleanTaskSuccess(true);
						}
					}
					ULS.SendTraceTag(6154260U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleting an installed app web with id {0} for app instance {1} on site {2}", new object[] { guid, base.AppInstanceId, base.SiteId });
					taskSuccess = this.EndTaskDeleteWeb(spsite, guid, true);
				}
				else
				{
					string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, appInstallationProperty, true);
					if (installWebChildWebUrl == null)
					{
						taskSuccess = new BooleanTaskSuccess(true);
					}
					else
					{
						ULS.SendTraceTag(6154261U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Rollback: Deleting the app web after a failed install with url {0} for app instance {1} on site {2}", new object[] { installWebChildWebUrl, base.AppInstanceId, base.SiteId });
						taskSuccess = this.EndTaskDeleteWeb(spsite, installWebChildWebUrl, true);
					}
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012CB6 RID: 76982 RVA: 0x007347CC File Offset: 0x007329CC
		public override TaskSuccess Recycle()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
			if (appInstallationProperty == null)
			{
				ULS.SendTraceTag(4216022U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Recycle: Recycle is not needed; the app web was not created.");
				return new BooleanTaskSuccess(true);
			}
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			base.PopErrorFromContext();
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			using (spsite)
			{
				string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, appInstallationProperty, true);
				if (installWebChildWebUrl == null)
				{
					return new BooleanTaskSuccess(true);
				}
				SPWeb spweb = spsite.OpenWeb(installWebChildWebUrl);
				if (spweb.Exists)
				{
					spweb.Recycle(true);
				}
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CB7 RID: 76983 RVA: 0x00734880 File Offset: 0x00732A80
		public override TaskSuccess RestoreFromRecycleBin()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebId");
			if (appInstallationProperty == null)
			{
				ULS.SendTraceTag(4216023U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Recycle: Recycle is not needed; the app web was not created.");
				return new BooleanTaskSuccess(true);
			}
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			base.PopErrorFromContext();
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			using (spsite)
			{
				Guid guid = Guid.Parse(appInstallationProperty);
				foreach (object obj in spsite.RecycleBin)
				{
					SPRecycleBinItem sprecycleBinItem = (SPRecycleBinItem)obj;
					if (sprecycleBinItem.ItemType == SPRecycleBinItemType.Web && sprecycleBinItem.WebId == guid)
					{
						sprecycleBinItem.Restore();
						break;
					}
				}
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CB8 RID: 76984 RVA: 0x00734974 File Offset: 0x00732B74
		internal TaskSuccess EndTaskDeleteWeb(SPSite installSite, string url, bool isRollBack)
		{
			ULS.SendTraceTag(1052686U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting web at url {0}", new object[] { url });
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb", new object[0])))
			{
				try
				{
					using (SPWeb spweb = installSite.OpenWeb(url))
					{
						taskSuccess = this.EndTaskDeleteWeb(installSite, spweb, isRollBack);
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6322145U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {2}; no web exists with url {3}.", new object[] { base.DatabaseTaskId, base.JobId, base.AppInstanceId, url });
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012CB9 RID: 76985 RVA: 0x00734A6C File Offset: 0x00732C6C
		internal TaskSuccess EndTaskDeleteWeb(SPSite installSite, Guid containerWebId, bool isRollBack)
		{
			ULS.SendTraceTag(6154262U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting web with id {0}", new object[] { containerWebId });
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb", new object[0])))
			{
				try
				{
					using (SPWeb spweb = installSite.OpenWeb(containerWebId))
					{
						taskSuccess = this.EndTaskDeleteWeb(installSite, spweb, isRollBack);
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6154263U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with id {2}.", new object[] { base.DatabaseTaskId, base.JobId, containerWebId, base.AppInstanceId });
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012CBA RID: 76986 RVA: 0x00734B70 File Offset: 0x00732D70
		private TaskSuccess EndTaskDeleteWeb(SPSite installSite, SPWeb containerWeb, bool isRollBack)
		{
			base.PushContentDBErrorToContext();
			if (!containerWeb.Exists)
			{
				ULS.SendTraceTag(140707U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with id {2}.", new object[] { base.DatabaseTaskId, base.JobId, containerWeb.ID, base.AppInstanceId });
				base.PopErrorFromContext();
				return new BooleanTaskSuccess(true);
			}
			if (isRollBack)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deactivating Features", new object[0])))
				{
					foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)containerWeb.Features))
					{
						base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Deactivation");
						spfeature.Deactivate(installSite, containerWeb, true);
						base.PopErrorFromContext();
					}
				}
			}
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Deleting Web", new object[0])))
			{
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_WebDeletion");
				containerWeb.Delete(true);
				base.PopErrorFromContext();
			}
			SPSite spsite = SPSite.TryGetSiteById(installSite.ID);
			if (spsite == null)
			{
				ULS.SendTraceTag(2409281U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Could not find site immediately after deleting the web ... rare, but probably ok");
				base.PopErrorFromContext();
				return new BooleanTaskSuccess(true);
			}
			TaskSuccess taskSuccess = null;
			using (spsite)
			{
				using (SPWeb spweb = spsite.OpenWeb(containerWeb.ID))
				{
					if (spweb.Exists)
					{
						ULS.SendTraceTag(2409282U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: Delete did not actually delete the web; failing the Task.");
						taskSuccess = new BooleanTaskSuccess(false);
						taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, base.GetType(), "AppLifecycleError_Unknown");
					}
					else
					{
						ULS.SendTraceTag(2409283U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: EndTaskDeleteWeb: The Web was successfully deleted.");
						taskSuccess = new BooleanTaskSuccess(true);
					}
				}
			}
			base.PopErrorFromContext();
			return taskSuccess;
		}

		// Token: 0x06012CBB RID: 76987 RVA: 0x00734DB0 File Offset: 0x00732FB0
		private string GetInstallWebChildWebUrl(SPSite installSite, string containerWebName)
		{
			return this.GetInstallWebChildWebUrl(installSite, containerWebName, false);
		}

		// Token: 0x06012CBC RID: 76988 RVA: 0x00734DBC File Offset: 0x00732FBC
		internal string GetInstallWebChildWebUrl(SPSite installSite, string containerWebName, bool expectNotExists)
		{
			ULS.SendTraceTag(1052690U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Getting child web url for name {0}.", new object[] { containerWebName });
			SPWeb spweb = null;
			try
			{
				spweb = installSite.OpenWeb(base.WebId);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2242702U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Web with Id '{0}' is not found.", new object[] { base.WebId });
				if (expectNotExists)
				{
					return null;
				}
				throw;
			}
			string text2;
			using (spweb)
			{
				string text = spweb.ServerRelativeUrl;
				if (!text.Equals("/", StringComparison.Ordinal))
				{
					text += "/";
				}
				text += containerWebName;
				ULS.SendTraceTag(1052691U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPUserCodeSolutionDeploymentGroup: GetInstallWebChildWebUrl: Getting child web url for name {0}; found url {1}", new object[] { containerWebName, text });
				text2 = text;
			}
			return text2;
		}

		// Token: 0x06012CBD RID: 76989 RVA: 0x00734EB8 File Offset: 0x007330B8
		private static string GetCopyName(string name)
		{
			return name + "_Copy";
		}

		// Token: 0x06012CBE RID: 76990 RVA: 0x00734EC8 File Offset: 0x007330C8
		public override TaskSuccess SetReadOnly()
		{
			ULS.SendTraceTag(1052692U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: SetReadOnly: Setting the App Web read-only");
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
			ULS.SendTraceTag(2479389U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: SetReadOnly: found containerweb {0}", new object[] { appInstallationProperty });
			base.PushContentDBErrorToContext();
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, appInstallationProperty);
				using (SPWeb spweb = spsite.OpenWeb(installWebChildWebUrl))
				{
					SprocWrappers.SetAppWebReadOnlyStatus(TaskContext.Current.Session, spsite.ID, spweb.ID, true);
					base.PopErrorFromContext();
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012CBF RID: 76991 RVA: 0x00734FA0 File Offset: 0x007331A0
		public override TaskSuccess UnSetReadOnly()
		{
			ULS.SendTraceTag(1052693U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
			ULS.SendTraceTag(2479390U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UnSetReadOnly: found containerweb {0}", new object[] { appInstallationProperty });
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			TaskSuccess taskSuccess;
			using (spsite)
			{
				string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, appInstallationProperty);
				using (SPWeb spweb = spsite.OpenWeb(installWebChildWebUrl))
				{
					SprocWrappers.SetAppWebReadOnlyStatus(TaskContext.Current.Session, spsite.ID, spweb.ID, false);
					base.PopErrorFromContext();
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012CC0 RID: 76992 RVA: 0x00735084 File Offset: 0x00733284
		private TaskSuccess DeleteCopyWebIfExists()
		{
			TaskSuccess taskSuccess;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: DeleteCopyWebIfExists", new object[0])))
			{
				ULS.SendTraceTag(1052701U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: DeleteCopyWebIfExists: Will delete the copy web if it exists");
				string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
				string copyName = SPUserCodeSolutionDeploymentGroup.GetCopyName(appInstallationProperty);
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, copyName);
					taskSuccess = this.EndTaskDeleteWeb(spsite, installWebChildWebUrl, false);
				}
			}
			return taskSuccess;
		}

		// Token: 0x17005AE0 RID: 23264
		// (get) Token: 0x06012CC1 RID: 76993 RVA: 0x0073512C File Offset: 0x0073332C
		// (set) Token: 0x06012CC2 RID: 76994 RVA: 0x00735134 File Offset: 0x00733334
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPUserCodeSolutionDeploymentGroupTaskData spuserCodeSolutionDeploymentGroupTaskData = value as SPUserCodeSolutionDeploymentGroupTaskData;
				this.taskState = spuserCodeSolutionDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012CC3 RID: 76995 RVA: 0x00735150 File Offset: 0x00733350
		public override TaskSuccess UpgradeOriginal()
		{
			ULS.SendTraceTag(2115600U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Will upgrade the original web");
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
				if (upgradeHelper.UseLogicOnlyUpgrade)
				{
					upgradeHelper.UpgradeOriginalWeb(spsite);
				}
				else
				{
					try
					{
						Guid containerWebIdFromAppInstallationProperties = this.GetContainerWebIdFromAppInstallationProperties();
						using (SPWeb spweb = spsite.OpenWeb(containerWebIdFromAppInstallationProperties))
						{
							this.UpgradeWeb(spweb);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5845006U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Failed to upgrade the app web with exception {0}", new object[] { ex });
						throw;
					}
				}
			}
			base.PopErrorFromContext();
			ULS.SendTraceTag(2115601U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginal: Upgraded the original web");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CC4 RID: 76996 RVA: 0x00735244 File Offset: 0x00733444
		public override TaskSuccess UpgradeOriginalRollback()
		{
			ULS.SendTraceTag(2115602U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Will roll back the upgraded original web by deleting it");
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
				Guid containerWebIdFromAppInstallationProperties = this.GetContainerWebIdFromAppInstallationProperties();
				SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
				if (upgradeHelper.UseLogicOnlyUpgrade)
				{
					using (SPWeb spweb = spsite.OpenWeb(containerWebIdFromAppInstallationProperties))
					{
						upgradeHelper.RestoreOriginalWeb(spsite, spweb, appInstallationProperty, containerWebIdFromAppInstallationProperties);
						goto IL_0221;
					}
				}
				try
				{
					using (SPWeb spweb2 = spsite.OpenWeb(containerWebIdFromAppInstallationProperties))
					{
						if (spweb2.Exists && !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
						{
							using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Deactivating Features", new object[0])))
							{
								foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)spweb2.Features))
								{
									base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Deactivation");
									spfeature.Deactivate(spsite, spweb2, true);
									base.PopErrorFromContext();
								}
							}
							using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Deleting web", new object[0])))
							{
								base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_UserCode_WebDeletion");
								spweb2.Delete(true);
								base.PopErrorFromContext();
							}
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6587599U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Nothing to cleanup in task {0} in job {1} for instance {2}; no app web exists with id {3}.", new object[] { base.DatabaseTaskId, base.JobId, base.AppInstanceId, containerWebIdFromAppInstallationProperties });
				}
				if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
				{
					using (SPWeb spweb3 = spsite.OpenWeb(base.WebId))
					{
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Restoring web", new object[0])))
						{
							this.RestoreWeb(spweb3, appInstallationProperty, true, true);
						}
					}
				}
				IL_0221:;
			}
			base.PopErrorFromContext();
			ULS.SendTraceTag(2115603U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: UpgradeOriginalRollback: Rolled back the original web");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CC5 RID: 76997 RVA: 0x0073557C File Offset: 0x0073377C
		public override TaskSuccess CreateBackup()
		{
			ULS.SendTraceTag(2115604U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Starting CreateCopy");
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
			ULS.SendTraceTag(2115605U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: CreateCopy found containerweb {0}", new object[] { appInstallationProperty });
			base.PushContentDBErrorToContext();
			List<string> list = null;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
				bool flag = upgradeHelper.CheckForLogicUpgradeByInstallingNewSolution(spsite, out list);
				if (flag)
				{
					SPUserEngagement.WriteLog("AppLifeCycleCreateBackupLogicUpgrade", null);
					ULS.SendTraceTag(3768909U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Using logic upgrade.");
					upgradeHelper.CloneFeaturesForLogicUpgrade(spsite);
				}
				else
				{
					SPUserEngagement.WriteLog("AppLifeCycleCreateBackupFullUpgrade", null);
					ULS.SendTraceTag(3768910U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Using full upgrade.");
					if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
					{
						return new BooleanTaskSuccess(true);
					}
				}
				try
				{
					using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
					{
						temporaryDirectory.EnsureDirectoryExists();
						string text = temporaryDirectory.FullPath + "\\app.backup";
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Exporting Web", new object[0])))
						{
							string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, appInstallationProperty);
							using (SPWeb spweb = spsite.OpenWeb(installWebChildWebUrl))
							{
								base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
								if (flag)
								{
									upgradeHelper.ExportToFile(text, spweb, list);
								}
								else
								{
									SPAppWebBackup spappWebBackup = new SPAppWebBackup(spweb);
									spappWebBackup.ExportToFile(text);
								}
								base.PopErrorFromContext();
							}
						}
						int num = Directory.GetFiles(temporaryDirectory.FullPath).Count<string>();
						ULS.SendTraceTag(2230032U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Exported {0} files", new object[] { num });
						base.SetAppInstallationProperty("BackupFileCount", num.ToString(CultureInfo.InvariantCulture));
						string text2 = "AppUpgradeBackup" + Guid.NewGuid().ToString() + ".backup";
						base.SetAppInstallationProperty("BackupFileName", text2);
						string[] fileNames = SPUserCodeSolutionDeploymentGroup.GetFileNames(text2, num);
						int i = 0;
						string text3 = text;
						while (i < num)
						{
							base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
							using (Stream stream = File.OpenRead(text3))
							{
								SPUserCodeSolutionDeploymentGroup.SaveStreamToStorage(SPResourcePath.FromNonCanonicalUrl(fileNames[i]), stream, spsite);
								i++;
								text3 = SPUserCodeSolutionDeploymentGroup.CombineSuffix(text, i);
							}
							base.PopErrorFromContext();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5845007U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: CreateBackup: PRIME backup failed with exception {0}", new object[] { ex });
					throw;
				}
			}
			base.PopErrorFromContext();
			ULS.SendTraceTag(2115606U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Finished CreateCopy");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CC6 RID: 76998 RVA: 0x007358F4 File Offset: 0x00733AF4
		public override TaskSuccess CreateBackupRollback()
		{
			SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
			upgradeHelper.CleanupNonActiveSolutions();
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
			{
				return new BooleanTaskSuccess(true);
			}
			string appInstallationProperty = base.GetAppInstallationProperty("BackupFileCount");
			string appInstallationProperty2 = base.GetAppInstallationProperty("BackupFileName");
			if (appInstallationProperty == null)
			{
				return new BooleanTaskSuccess(true);
			}
			if (appInstallationProperty2 == null)
			{
				base.SetAppInstallationProperty("BackupFileCount", null);
				return new BooleanTaskSuccess(true);
			}
			base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				int num = int.Parse(appInstallationProperty, CultureInfo.InvariantCulture);
				foreach (string text in SPUserCodeSolutionDeploymentGroup.GetFileNames(appInstallationProperty2, num))
				{
					SPUserCodeSolutionDeploymentGroup.DeleteStreamFromStorageIfExists(text, spsite);
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CC7 RID: 76999 RVA: 0x007359D8 File Offset: 0x00733BD8
		private static string[] GetFileNames(string baseFileName, int totalFileCount)
		{
			List<string> list = new List<string>();
			int i = 0;
			string text = baseFileName;
			while (i < totalFileCount)
			{
				list.Add(text);
				i++;
				text = SPUserCodeSolutionDeploymentGroup.CombineSuffix(baseFileName, i);
			}
			return list.ToArray();
		}

		// Token: 0x06012CC8 RID: 77000 RVA: 0x00735A10 File Offset: 0x00733C10
		private static string CombineSuffix(string baseFileName, int suffix)
		{
			string[] array = baseFileName.Split(new char[] { '.' });
			array.Count<string>();
			return string.Concat(new object[]
			{
				array[0],
				suffix,
				".",
				array[1]
			});
		}

		// Token: 0x06012CC9 RID: 77001 RVA: 0x00735A64 File Offset: 0x00733C64
		private static void SaveStreamToStorage(SPResourcePath key, Stream s, SPSite site)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: SaveStreamToStorage", new object[0])))
			{
				SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
				SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
				spfileCollectionAddParameters.Overwrite = false;
				spfileCollectionAddParameters.CheckInComment = string.Empty;
				spfileCollectionAddParameters.CheckRequiredFields = false;
				catalog.RootFolder.Files.Add(key, s, spfileCollectionAddParameters);
			}
		}

		// Token: 0x06012CCA RID: 77002 RVA: 0x00735AE4 File Offset: 0x00733CE4
		private static void DeleteStreamFromStorageIfExists(string key, SPSite site)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: DeleteStreamFromStorageIfExists", new object[0])))
			{
				SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
				SPFileCollection files = catalog.RootFolder.Files;
				SPFile fileByUrlNoThrow = files.GetFileByUrlNoThrow(key);
				if (fileByUrlNoThrow != null)
				{
					fileByUrlNoThrow.Delete();
				}
			}
		}

		// Token: 0x06012CCB RID: 77003 RVA: 0x00735B50 File Offset: 0x00733D50
		private static Stream TryGetStreamFromStorage(string key, SPSite site)
		{
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: TryGetStreamFromStorage", new object[0])))
			{
				SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
				SPFile fileByUrlNoThrow = catalog.RootFolder.Files.GetFileByUrlNoThrow(key);
				if (fileByUrlNoThrow == null)
				{
					stream = null;
				}
				else
				{
					stream = fileByUrlNoThrow.OpenBinaryStream();
				}
			}
			return stream;
		}

		// Token: 0x06012CCC RID: 77004 RVA: 0x00735BC0 File Offset: 0x00733DC0
		public override TaskSuccess RestoreFromBackupAndUpgradeAndRemove()
		{
			ULS.SendTraceTag(5845008U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemove starting.");
			SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
			if (upgradeHelper.UseLogicOnlyUpgrade)
			{
				return new BooleanTaskSuccess(true);
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
			{
				return new BooleanTaskSuccess(true);
			}
			TaskSuccess taskSuccess;
			try
			{
				base.PushContentDBErrorToContext();
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
						string copyName = SPUserCodeSolutionDeploymentGroup.GetCopyName(appInstallationProperty);
						this.RestoreWeb(spweb, copyName, false, true);
						string installWebChildWebUrl = this.GetInstallWebChildWebUrl(spsite, copyName);
						using (SPWeb spweb2 = spsite.OpenWeb(installWebChildWebUrl))
						{
							this.UpgradeWeb(spweb2);
						}
					}
				}
				base.PopErrorFromContext();
				taskSuccess = this.DeleteCopyWebIfExists();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5845009U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemove failed with exception {0}.", new object[] { ex });
				throw;
			}
			return taskSuccess;
		}

		// Token: 0x06012CCD RID: 77005 RVA: 0x00735D04 File Offset: 0x00733F04
		internal void RestoreWeb(SPWeb parent, string webName, bool preserveIds, bool doWebRename)
		{
			SPSite site = parent.Site;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: RestoreWeb", new object[0])))
			{
				string appInstallationProperty = base.GetAppInstallationProperty("BackupFileName");
				string appInstallationProperty2 = base.GetAppInstallationProperty("BackupFileCount");
				int num = int.Parse(appInstallationProperty2, CultureInfo.InvariantCulture);
				string[] fileNames = SPUserCodeSolutionDeploymentGroup.GetFileNames(appInstallationProperty, num);
				base.PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
				using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
				{
					temporaryDirectory.EnsureDirectoryExists();
					foreach (string text in fileNames)
					{
						using (Stream stream = SPUserCodeSolutionDeploymentGroup.TryGetStreamFromStorage(text, site))
						{
							if (stream == null)
							{
								throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SnapshotMissing", new object[0]));
							}
							string text2 = temporaryDirectory.FullPath + "\\" + text;
							using (Stream stream2 = File.OpenWrite(text2))
							{
								stream.CopyTo(stream2);
								stream2.Flush();
							}
						}
					}
					SPAppWebBackup.ImportFromFile(site, parent, webName, temporaryDirectory.FullPath, appInstallationProperty, preserveIds, doWebRename);
				}
				base.PopErrorFromContext();
				base.PushContentDBErrorToContext();
				string installWebChildWebUrl = this.GetInstallWebChildWebUrl(site, webName);
				SPWeb spweb = site.OpenWeb(installWebChildWebUrl);
				if (doWebRename)
				{
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(parent, base.AppInstanceId);
					SPUserCodeSolutionDeploymentGroup.GrantPermissions(spweb, appInstance);
				}
				base.PopErrorFromContext();
			}
		}

		// Token: 0x06012CCE RID: 77006 RVA: 0x00735EE8 File Offset: 0x007340E8
		private void UpgradeWeb(SPWeb web)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup: UpgradeWeb", new object[0])))
			{
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
				{
					SPUserCodeSolutionAppPart userCodePartFromPartCollection = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts);
					base.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_Upgrade");
					SPUserSolution spuserSolution = SPUserCodeSolutionDeploymentGroup.AddOrUpgradeSolution(web, userCodePartFromPartCollection.UserCodeSolutionPackage, true);
					SPUserCodeSolutionDeploymentGroup.ActivateSolution(web, spuserSolution);
					base.PopErrorFromContext();
				}
			}
		}

		// Token: 0x06012CCF RID: 77007 RVA: 0x00735F88 File Offset: 0x00734188
		public override TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback()
		{
			ULS.SendTraceTag(5845010U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: RestoreFromBackupAndUpgradeAndRemoveRollback starting.");
			SPUserCodeSolutionDeploymentGroup.UpgradeHelper upgradeHelper = new SPUserCodeSolutionDeploymentGroup.UpgradeHelper(this);
			if (upgradeHelper.UseLogicOnlyUpgrade)
			{
				return new BooleanTaskSuccess(true);
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppUpgradeNoPrime, base.SiteSubscriptionId))
			{
				return new BooleanTaskSuccess(true);
			}
			return this.DeleteCopyWebIfExists();
		}

		// Token: 0x06012CD0 RID: 77008 RVA: 0x00735FE0 File Offset: 0x007341E0
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(1401566U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			throw new NotImplementedException();
		}

		// Token: 0x06012CD1 RID: 77009 RVA: 0x0073601D File Offset: 0x0073421D
		public override TaskSuccess RollbackRestore()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012CD2 RID: 77010 RVA: 0x00736025 File Offset: 0x00734225
		public void FinalDeploy()
		{
			this.Fixup();
		}

		// Token: 0x06012CD3 RID: 77011 RVA: 0x0073602D File Offset: 0x0073422D
		public void FinalRollback()
		{
		}

		// Token: 0x06012CD4 RID: 77012 RVA: 0x00736030 File Offset: 0x00734230
		private void Fixup()
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					string appInstallationProperty = base.GetAppInstallationProperty("containerWebName");
					string text = SPUrlUtility.CombineUrl(spweb.ServerRelativeUrl, appInstallationProperty);
					using (SPWeb spweb2 = spsite.OpenWeb(text))
					{
						try
						{
							string appInstallationProperty2 = base.GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
							if (!string.IsNullOrEmpty(appInstallationProperty2))
							{
								string databaseConnectionString = this.GetDatabaseConnectionString();
								ULS.SendTraceTag(1667102U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: Fixup: Fixing up the SQL Azure Db connection properties in the BDC model provisioned for App instance {0}.", new object[] { base.AppInstanceId });
								SqlAzureBdcConnectionUtility.FixupBdcModelWithSqlAzureConnectionProperties(base.AppInstanceId, spweb2, databaseConnectionString, appInstallationProperty2);
							}
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(910784U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPUserCodeSolutionDeploymentGroup: Fixup:  Failed to complete the fixup. Exception: {0} {1}", new object[]
							{
								ex,
								TaskContext.Current.ToString()
							});
							throw;
						}
					}
				}
			}
			base.PopErrorFromContext();
		}

		// Token: 0x06012CD5 RID: 77013 RVA: 0x00736178 File Offset: 0x00734378
		private string GetDatabaseConnectionString()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("DatabaseCredentialsTargetAppId");
			string appInstallationProperty2 = base.GetAppInstallationProperty("DbName");
			Guid guid = Guid.Parse(base.GetAppInstallationProperty("ServerReferenceId"));
			return SPDatabaseDeploymentGroup.GetConnectionStringForApp(appInstallationProperty, base.SiteId, appInstallationProperty2, guid);
		}

		// Token: 0x06012CD6 RID: 77014 RVA: 0x007361BC File Offset: 0x007343BC
		internal Guid GetContainerWebIdFromAppInstallationProperties()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("containerWebId");
			return new Guid(appInstallationProperty);
		}

		// Token: 0x06012CD7 RID: 77015 RVA: 0x007361DC File Offset: 0x007343DC
		public Dictionary<string, ITokenValue> GetTokens()
		{
			Dictionary<string, ITokenValue> dictionary = new Dictionary<string, ITokenValue>();
			Guid containerWebIdFromAppInstallationProperties = this.GetContainerWebIdFromAppInstallationProperties();
			ULS.SendTraceTag(1052743U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: GetTokens: Adding token ~appWebId = {0}", new object[] { containerWebIdFromAppInstallationProperties });
			dictionary.Add("appWebUrl", new WebIdTokenValue(containerWebIdFromAppInstallationProperties));
			return dictionary;
		}

		// Token: 0x06012CD8 RID: 77016 RVA: 0x0073622F File Offset: 0x0073442F
		public void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId)
		{
			base.SetAppInstallationProperty("DatabaseCredentialsTargetAppId", sssTargetAppId);
			base.SetAppInstallationProperty("DbName", databaseName);
			base.SetAppInstallationProperty("ServerReferenceId", serverReferenceId.ToString());
		}

		// Token: 0x06012CD9 RID: 77017 RVA: 0x00736261 File Offset: 0x00734461
		public Guid GetSearchConfigWebId()
		{
			return this.GetContainerWebIdFromAppInstallationProperties();
		}

		// Token: 0x0400C582 RID: 50562
		private const string DefaultAppWebTemplate = "APP#0";

		// Token: 0x0400C583 RID: 50563
		internal const string ContainerWebNamePropertyName = "containerWebName";

		// Token: 0x0400C584 RID: 50564
		internal const string ContainerWebIdPropertyName = "containerWebId";

		// Token: 0x0400C585 RID: 50565
		internal const string OriginalContainerWebIdKey = "OriginalContainerWebId";

		// Token: 0x0400C586 RID: 50566
		internal const string OriginalCopyWebIdKey = "OriginalCopyWebId";

		// Token: 0x0400C587 RID: 50567
		internal const string DbCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

		// Token: 0x0400C588 RID: 50568
		internal const string DbName = "DbName";

		// Token: 0x0400C589 RID: 50569
		internal const string ServerReferenceId = "ServerReferenceId";

		// Token: 0x0400C58A RID: 50570
		internal const string BackupFileCountKey = "BackupFileCount";

		// Token: 0x0400C58B RID: 50571
		private const string BackupFileNameKey = "BackupFileName";

		// Token: 0x0400C58C RID: 50572
		private const string AppUpgradeBackupPrefix = "AppUpgradeBackup";

		// Token: 0x0400C58D RID: 50573
		private const string UseLogicUpgradeKey = "UseLogicUpgrade";

		// Token: 0x02001DB2 RID: 7602
		internal class UpgradeHelper
		{
			// Token: 0x06012CDA RID: 77018 RVA: 0x00736269 File Offset: 0x00734469
			public UpgradeHelper(SPUserCodeSolutionDeploymentGroup sPUserCodeSolutionDeploymentGroup)
			{
				this.m_userCodeSolutionDeploymentGroup = sPUserCodeSolutionDeploymentGroup;
			}

			// Token: 0x17005AE1 RID: 23265
			// (get) Token: 0x06012CDB RID: 77019 RVA: 0x00736278 File Offset: 0x00734478
			internal bool UseLogicOnlyUpgrade
			{
				get
				{
					string appInstallationProperty = this.m_userCodeSolutionDeploymentGroup.GetAppInstallationProperty("UseLogicUpgrade");
					return appInstallationProperty != null && bool.Parse(appInstallationProperty);
				}
			}

			// Token: 0x06012CDC RID: 77020 RVA: 0x007362A4 File Offset: 0x007344A4
			internal bool CheckForLogicUpgradeByInstallingNewSolution(SPSite installSite, out List<string> appWebFiles)
			{
				bool flag = true;
				appWebFiles = new List<string>();
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Check for logic Upgrade by installing solution", new object[0])))
				{
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(this.m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
					{
						if (spappPackage.AppManifest.UpgradedEventEndpoint != null)
						{
							ULS.SendTraceTag(3768911U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CheckForLogicUpgradeByInstallingNewSolution: Not using logic upgrade because Upgrade event callout exists for the app package.");
							flag = false;
						}
						else
						{
							Guid containerWebIdFromAppInstallationProperties = this.m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
							using (SPWeb spweb = installSite.OpenWeb(containerWebIdFromAppInstallationProperties))
							{
								SPUserCodeSolutionAppPart userCodePartFromPartCollection = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts);
								SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
								Dictionary<string, SPUserSolutionFile> dictionary = new Dictionary<string, SPUserSolutionFile>();
								SPUserSolution solutionFromPackage = userCodeSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, SPSolutionLevel.Installing, null, spweb, true, out dictionary);
								SPUserCodeSolutionPackage.AddToSolutionsTable(spweb.Site, solutionFromPackage, userCodeSolutionPackage.SolutionHash, -1, dictionary);
								SPUserSolutionCollection spuserSolutionCollection = new SPUserSolutionCollection(spweb, SPSolutionLevel.Installing);
								SPUserSolution spuserSolution = spuserSolutionCollection[userCodeSolutionPackage.SolutionId];
								List<SPUserSolution> list = new List<SPUserSolution> { spuserSolution };
								SPUserSolutionListFeatureDefinitionProvider spuserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(list, installSite.CompatibilityLevel);
								SPFeatureDefinitionCollection featureDefinitions = spuserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
								foreach (SPFeatureDefinition spfeatureDefinition in featureDefinitions)
								{
									SPFeature spfeature = spweb.Features[spfeatureDefinition.Id];
									if (spfeature == null)
									{
										ULS.SendTraceTag(3768912U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because new features exist in the new solution.");
										flag = false;
										break;
									}
									foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in spfeatureDefinition.UpgradeActions)
									{
										if (SPVersionRange.InRange(spfeatureUpgradeAction.VersionRange, spfeature.Version))
										{
											SPApplyElementManifestsUpgradeAction spapplyElementManifestsUpgradeAction = spfeatureUpgradeAction as SPApplyElementManifestsUpgradeAction;
											if (spapplyElementManifestsUpgradeAction == null)
											{
												ULS.SendTraceTag(3768913U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because unsupported upgrade actions exist in the new solution.");
												flag = false;
												break;
											}
											SPElementDefinitionCollection spelementDefinitionCollection = new SPElementDefinitionCollection(spfeatureDefinition, CultureInfo.InvariantCulture);
											SPFeatureDefinition.AddElementDefinitionsToCollection(CultureInfo.InvariantCulture, spelementDefinitionCollection, spapplyElementManifestsUpgradeAction.ElementManifests);
											foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
											{
												SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
												if (!spelementDefinition.SupportsAppLogicUpgrade(spweb))
												{
													ULS.SendTraceTag(3768914U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPUserCodeSolutionDeploymentGroup: CreateBackup: Not using logic upgrade because unsupported elements exist in the new solution. Unsupported element type {0}", new object[] { spelementDefinition.GetType().FullName });
													flag = false;
													break;
												}
												SPModuleElement spmoduleElement = spelementDefinition as SPModuleElement;
												if (spmoduleElement != null)
												{
													appWebFiles.AddRange(spmoduleElement.ModuleFiles);
												}
											}
											if (!flag)
											{
												break;
											}
										}
									}
									if (!flag)
									{
										break;
									}
								}
							}
						}
					}
					this.m_userCodeSolutionDeploymentGroup.SetAppInstallationProperty("UseLogicUpgrade", flag.ToString(CultureInfo.InvariantCulture));
				}
				return flag;
			}

			// Token: 0x06012CDD RID: 77021 RVA: 0x0073662C File Offset: 0x0073482C
			internal void CleanupNonActiveSolutions()
			{
				using (SPSite spsite = new SPSite(this.m_userCodeSolutionDeploymentGroup.SiteId))
				{
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(this.m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
					{
						Guid containerWebIdFromAppInstallationProperties = this.m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
						Guid solutionId = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts).UserCodeSolutionPackage.SolutionId;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CleanUpPreviousSolutionInstallData(new Guid?(this.m_userCodeSolutionDeploymentGroup.SiteId), new Guid?(containerWebIdFromAppInstallationProperties), new Guid?(solutionId)))
						{
							spsite.SqlSession.ExecuteNonQuery(spsqlCommand);
							int returnValue = spsqlCommand.ReturnValue;
							if (returnValue != 0)
							{
								ULS.SendTraceTag(3768915U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CleanUpPreviousSolutionInstallData Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, solutionId, containerWebIdFromAppInstallationProperties });
							}
						}
					}
				}
			}

			// Token: 0x06012CDE RID: 77022 RVA: 0x00736758 File Offset: 0x00734958
			internal bool ExportToFile(string firstFilePath, SPWeb containerWeb, List<string> appWebFiles)
			{
				SPAppWebBackup spappWebBackup = new SPAppWebBackup(containerWeb);
				if (appWebFiles != null)
				{
					List<string> list = new List<string>(appWebFiles.Count);
					foreach (string text in appWebFiles)
					{
						SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(text, false));
						if (containerWeb.GetFile(spresourcePath).CheckExists())
						{
							list.Add(text);
						}
					}
					if (list.Count > 0)
					{
						spappWebBackup.ExportToFile(firstFilePath, list);
						return true;
					}
				}
				return false;
			}

			// Token: 0x06012CDF RID: 77023 RVA: 0x007367EC File Offset: 0x007349EC
			internal void CloneFeaturesForLogicUpgrade(SPSite installSite)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Clone Features for logic Upgrade", new object[0])))
				{
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(this.m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
					{
						Guid containerWebIdFromAppInstallationProperties = this.m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
						using (SPWeb spweb = installSite.OpenWeb(containerWebIdFromAppInstallationProperties))
						{
							SPUserCodeSolutionAppPart userCodePartFromPartCollection = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts);
							SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
							SPUserSolution spuserSolution = null;
							SPUserSolutionCollection spuserSolutionCollection = new SPUserSolutionCollection(spweb, SPSolutionLevel.Installing);
							spuserSolution = spuserSolutionCollection[userCodeSolutionPackage.SolutionId];
							List<SPUserSolution> list = new List<SPUserSolution> { spuserSolution };
							SPUserSolutionListFeatureDefinitionProvider spuserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(list, installSite.CompatibilityLevel);
							SPFeatureDefinitionCollection featureDefinitions = spuserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
							this.m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_FeatureClone");
							foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(spuserSolution, installSite, spweb, true))
							{
								SPFeatureDefinition spfeatureDefinition = featureDefinitions[spfeature.DefinitionId];
								if (null != spfeatureDefinition)
								{
									using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CloneFeature(new Guid?(installSite.ID), new Guid?(containerWebIdFromAppInstallationProperties), new Guid?(spfeature.DefinitionId), new Guid?(spuserSolution.SolutionId), new Guid?(containerWebIdFromAppInstallationProperties), new int?((int)spfeature.SolutionLevel), new int?((int)spfeatureDefinition.SPFeatureDefinitionContext.SolutionLevel)))
									{
										installSite.SqlSession.ExecuteNonQuery(spsqlCommand);
										int returnValue = spsqlCommand.ReturnValue;
										if (returnValue != 0)
										{
											string text = string.Format(CultureInfo.InvariantCulture, "proc_CloneFeature Sql Error {0}. Job: {1} WebUrl: {2} Feature: {3}", new object[]
											{
												spsqlCommand.ReturnValue,
												this.m_userCodeSolutionDeploymentGroup.JobId,
												spweb.Url,
												spfeature.DefinitionId
											});
											ULS.SendTraceTag(3768918U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text);
											throw new SPException(text);
										}
									}
								}
							}
							this.m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
						}
					}
				}
			}

			// Token: 0x06012CE0 RID: 77024 RVA: 0x00736AA4 File Offset: 0x00734CA4
			internal void UpgradeOriginalWeb(SPSite site)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Upgrade Web for logic Upgrade", new object[0])))
				{
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(this.m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
					{
						Guid containerWebIdFromAppInstallationProperties = this.m_userCodeSolutionDeploymentGroup.GetContainerWebIdFromAppInstallationProperties();
						SPUserCodeSolutionAppPart userCodePartFromPartCollection = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts);
						SPUserCodeSolutionPackage userCodeSolutionPackage = userCodePartFromPartCollection.UserCodeSolutionPackage;
						using (SPWeb spweb = site.OpenWeb(containerWebIdFromAppInstallationProperties))
						{
							SPUserSolutionCollection spuserSolutionCollection = new SPUserSolutionCollection(spweb, SPSolutionLevel.Installing);
							SPUserSolution spuserSolution = spuserSolutionCollection[userCodeSolutionPackage.SolutionId];
							List<SPUserSolution> list = new List<SPUserSolution> { spuserSolution };
							SPUserSolutionListFeatureDefinitionProvider spuserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(list, site.CompatibilityLevel);
							SPFeatureDefinitionCollection featureDefinitions = spuserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
							this.m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_UserCode_FeatureUpgrade");
							foreach (SPFeature spfeature in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(spuserSolution, site, spweb, true))
							{
								SPFeatureDefinition spfeatureDefinition = featureDefinitions[spfeature.DefinitionId];
								if (null != spfeatureDefinition)
								{
									SPFeature spfeature2 = new SPFeature(spfeatureDefinition, null, spweb, spfeature.Version, null);
									IEnumerable<Exception> enumerable = spfeature2.Upgrade(false);
									string text;
									if (!SPUserSolutionCollection.ValidateFeatureUpgradeSucceeded(spfeature2, enumerable, out text))
									{
										ULS.SendTraceTag(3768919U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Encountered failure upgrading features in the app web. Error Message: {0}", new object[] { text });
										throw new SPException(text);
									}
								}
							}
							this.m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
							this.m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_ContentDatabase");
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionSwap(new Guid?(site.ID), new Guid?(containerWebIdFromAppInstallationProperties), new Guid?(userCodeSolutionPackage.SolutionId)))
							{
								site.SqlSession.ExecuteNonQuery(spsqlCommand);
								int returnValue = spsqlCommand.ReturnValue;
								if (returnValue != 0)
								{
									string text2 = string.Format(CultureInfo.InvariantCulture, "proc_TargetWebSolutionSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, userCodeSolutionPackage.SolutionId, containerWebIdFromAppInstallationProperties });
									ULS.SendTraceTag(3768920U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text2);
									throw new SPException(text2);
								}
							}
							this.m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
						}
					}
				}
			}

			// Token: 0x06012CE1 RID: 77025 RVA: 0x00736D8C File Offset: 0x00734F8C
			internal void RestoreOriginalWeb(SPSite site, SPWeb containerWeb, string containerWebName, Guid containerWebId)
			{
				using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPUserCodeSolutionDeploymentGroup.UpgradeHelper: Restore Web for logic Upgrade", new object[0])))
				{
					this.RestorePrimePackage(containerWeb, containerWebName);
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(this.m_userCodeSolutionDeploymentGroup.GetAppPackageStream()))
					{
						Guid solutionId = SPUserCodeSolutionDeploymentGroup.GetUserCodePartFromPartCollection(spappPackage.AppParts).UserCodeSolutionPackage.SolutionId;
						this.m_userCodeSolutionDeploymentGroup.PushErrorToContext(SPAppInstanceErrorType.Transient, "AppLifecycleError_Common_ContentDatabase");
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionRollbackSwap(new Guid?(site.ID), new Guid?(containerWebId), new Guid?(solutionId)))
						{
							site.SqlSession.ExecuteNonQuery(spsqlCommand);
							int returnValue = spsqlCommand.ReturnValue;
							if (returnValue != 0)
							{
								string text = string.Format(CultureInfo.InvariantCulture, "proc_TargetWebSolutionRollbackSwap Sql Error {0}. SolutionId {1}, WebId {2}", new object[] { spsqlCommand.ReturnValue, solutionId, containerWebId });
								ULS.SendTraceTag(3768921U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, text);
								throw new SPException(text);
							}
						}
						this.m_userCodeSolutionDeploymentGroup.PopErrorFromContext();
					}
				}
			}

			// Token: 0x06012CE2 RID: 77026 RVA: 0x00736EE8 File Offset: 0x007350E8
			internal void RestorePrimePackage(SPWeb containerWeb, string containerWebName)
			{
				string appInstallationProperty = this.m_userCodeSolutionDeploymentGroup.GetAppInstallationProperty("BackupFileCount");
				int num = int.Parse(appInstallationProperty, CultureInfo.InvariantCulture);
				if (num > 0)
				{
					this.m_userCodeSolutionDeploymentGroup.RestoreWeb(containerWeb, containerWebName, true, false);
					return;
				}
				ULS.SendTraceTag(6354259U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "No PRIME package to restore for this app");
			}

			// Token: 0x0400C58E RID: 50574
			private SPUserCodeSolutionDeploymentGroup m_userCodeSolutionDeploymentGroup;
		}
	}
}
