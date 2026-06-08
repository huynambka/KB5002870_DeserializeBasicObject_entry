using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Cryptography;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Packaging;

internal class SPTargetWebDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
{
	private string m_validationXsdPath;

	private SPAppInstanceErrorDetails FailureReason;

	private bool m_isClientSideSolution;

	internal override Guid DeploymentId => new Guid("{9E7893CF-0C1A-4362-A8CB-5883DEB449B7}");

	protected override ITaskData TaskState
	{
		get
		{
			return base.TaskState;
		}
		set
		{
			base.TaskState = value;
			if (value is SPTargetWebAppDeploymentGroupTaskData sPTargetWebAppDeploymentGroupTaskData)
			{
				IsClientSideSolution = sPTargetWebAppDeploymentGroupTaskData.IsClientSideSolution;
			}
		}
	}

	internal bool IsClientSideSolution
	{
		get
		{
			return m_isClientSideSolution;
		}
		set
		{
			m_isClientSideSolution = value;
			if (TaskState is SPTargetWebAppDeploymentGroupTaskData sPTargetWebAppDeploymentGroupTaskData)
			{
				sPTargetWebAppDeploymentGroupTaskData.IsClientSideSolution = value;
			}
		}
	}

	private string ValidationXsdPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_validationXsdPath))
			{
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					if (IsClientSideSolution)
					{
						m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebclientsidefeatures.xsd", 15);
					}
					else
					{
						m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
					}
				}
				else
				{
					m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
				}
			}
			return m_validationXsdPath;
		}
	}

	public SPTargetWebDeploymentGroup()
	{
	}

	internal SPTargetWebDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPTargetWebAppDeploymentGroupTaskData())
	{
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	public override TaskSuccess Deploy()
	{
		bool flag = false;
		PushContentDBErrorToContext();
		using (SPSite site = new SPSite(base.SiteId))
		{
			flag = InstallOrUpgrade(site, out var solutionId, out var swapNeeded);
			if (flag && swapNeeded)
			{
				flag = Swap(site, base.WebId, solutionId);
				bool flag2 = CleanupPreviousInstallData(site, base.WebId, solutionId);
				if (flag)
				{
					flag = flag2;
				}
			}
		}
		PopErrorFromContext();
		TaskSuccess taskSuccess = new BooleanTaskSuccess(flag);
		taskSuccess.FailureReason = FailureReason;
		return taskSuccess;
	}

	public override TaskSuccess Rollback()
	{
		bool flag = false;
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			flag = true;
		}
		else
		{
			using (sPSite)
			{
				Guid empty = Guid.Empty;
				try
				{
					empty = GetSolutionIdFromAppInstanceId(sPSite, base.WebId, base.AppInstanceId);
				}
				catch (FileNotFoundException)
				{
					return new BooleanTaskSuccess(s: true);
				}
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_RemoveTargetWebSolution(sPSite.ID, base.WebId, empty);
				sPSite.SqlSession.ExecuteNonQuery(sPSqlCommand);
				flag = sPSqlCommand.ReturnValue == 0;
				if (!flag)
				{
					ULS.SendTraceTag(915033u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_RemoveTargetWebSolution Sql Error {0}. SolutionId {1}, WebId {2}", sPSqlCommand.ReturnValue, empty, base.WebId);
				}
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(flag);
	}

	public override TaskSuccess SetReadOnly()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateCopy()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeCopy()
	{
		bool s = false;
		PushContentDBErrorToContext();
		using (SPSite site = new SPSite(base.SiteId))
		{
			bool swapNeeded = false;
			s = InstallOrUpgrade(site, out var _, out swapNeeded);
		}
		PopErrorFromContext();
		TaskSuccess taskSuccess = new BooleanTaskSuccess(s);
		taskSuccess.FailureReason = FailureReason;
		return taskSuccess;
	}

	public override TaskSuccess RollbackCreateOrUpgradeCopy()
	{
		bool s = false;
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			s = true;
		}
		else
		{
			using (sPSite)
			{
				Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(sPSite, base.WebId, base.AppInstanceId);
				s = CleanupPreviousInstallData(sPSite, base.WebId, solutionIdFromAppInstanceId);
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s);
	}

	public override TaskSuccess Swap()
	{
		bool s = false;
		PushContentDBErrorToContext();
		using (SPSite site = new SPSite(base.SiteId))
		{
			Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(site, base.WebId, base.AppInstanceId);
			s = Swap(site, base.WebId, solutionIdFromAppInstanceId);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s);
	}

	public override TaskSuccess RollbackSwap()
	{
		bool s = false;
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			s = true;
		}
		else
		{
			using (sPSite)
			{
				Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(sPSite, base.WebId, base.AppInstanceId);
				s = RollbackSwap(sPSite, base.WebId, solutionIdFromAppInstanceId);
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s);
	}

	public override TaskSuccess DeprovisionOriginal()
	{
		bool s = false;
		PushContentDBErrorToContext();
		using (SPSite site = new SPSite(base.SiteId))
		{
			Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(site, base.WebId, base.AppInstanceId);
			s = CleanupPreviousInstallData(site, base.WebId, solutionIdFromAppInstanceId);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(1401561u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", TaskContext.Current.ToString());
		throw new NotImplementedException();
	}

	public override TaskSuccess RollbackRestore()
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = SPSite.TryGetSiteById(base.SiteId))
		{
			if (sPSite != null)
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
				SPUserSolution sPUserSolution = null;
				try
				{
					Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(sPWeb, base.AppInstanceId);
					SPUserSolutionCollection solutions = sPWeb.Solutions;
					sPUserSolution = solutions[solutionIdFromAppInstanceId];
				}
				catch (Exception)
				{
				}
				if (sPUserSolution != null)
				{
					foreach (SPFeature item in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(sPUserSolution, sPSite, sPWeb, ignoreSolutionLevel: true))
					{
						string displayName = item.Definition.DisplayName;
						Guid definitionId = item.DefinitionId;
						try
						{
							item.Deactivate(sPSite, sPWeb, fForce: true);
						}
						catch (Exception ex2)
						{
							string output = SPResource.GetString("DeactivateFeatureErrorInAppRevoke", displayName, definitionId, base.AppInstanceId, sPWeb.ID, ex2.ToString());
							ULS.SendTraceTag(2360656u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output);
						}
					}
				}
			}
			else if (base.IsSiteRecycled)
			{
				SetRollbackRestoreSkippedFlag(skipped: true);
				ULS.SendTraceTag(2762254u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
			else
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				ULS.SendTraceTag(2762255u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	private bool InstallOrUpgrade(SPSite site, out Guid? solutionId, out bool swapNeeded)
	{
		solutionId = null;
		swapNeeded = true;
		using (SPAppPackage appPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
		{
			using SPWeb sPWeb = site.OpenWeb(base.WebId);
			Guid solutionIdFromAppInstanceId = GetSolutionIdFromAppInstanceId(sPWeb, base.AppInstanceId);
			string text = GetProductTitleFromPackage(appPackage);
			if (string.IsNullOrEmpty(text))
			{
				text = solutionIdFromAppInstanceId.ToString();
			}
			try
			{
				SPUserSolution sPUserSolution = null;
				SPSolutionLevel solutionLevel = SPSolutionLevel.Installing;
				sPUserSolution = GenerateAndActivateUserSolutionFromPackage(sPWeb, appPackage, solutionIdFromAppInstanceId, text, solutionLevel);
				List<SPUserSolution> list = new List<SPUserSolution>();
				list.Add(sPUserSolution);
				SPUserSolutionListFeatureDefinitionProvider sPUserSolutionListFeatureDefinitionProvider = new SPUserSolutionListFeatureDefinitionProvider(list, site.CompatibilityLevel);
				SPFeatureDefinitionCollection featureDefinitions = sPUserSolutionListFeatureDefinitionProvider.FeatureDefinitions;
				List<Guid> list2 = new List<Guid>();
				SPUserSolutionWebPartData sPUserSolutionWebPartData = new SPUserSolutionWebPartData();
				foreach (SPFeatureDefinition item in featureDefinitions)
				{
					if (item.Scope != SPFeatureScope.Web)
					{
						PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotAddWebScopeSolutionToSiteScopeCollection"));
					}
					item.ValidateDefinition(ValidationXsdPath);
					AddWebPartFileImportFiles(sPWeb, item, sPUserSolution.SolutionId, item.FeatureId, sPUserSolutionWebPartData);
					list2.Add(item.Id);
				}
				byte[] webPartDataXml = sPUserSolutionWebPartData.GetWebPartDataXml();
				if (webPartDataXml != null)
				{
					ULS.SendTraceTag(2418758u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Adding WebPartData. Job: {0} WebUrl: {1} Product: {2}", base.JobId, sPWeb.Url, text);
					using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSolutionWebPartData(site.ID, base.WebId, sPUserSolution.SolutionId, (int)sPUserSolution.SolutionLevel, sPUserSolution.Signature, webPartDataXml);
					site.SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						ULS.SendTraceTag(2418759u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_UpdateSolutionWebPartData  Sql Error {0}. Job: {1} WebUrl: {2} Product: {3}", sPSqlCommand.ReturnValue, base.JobId, sPWeb.Url, text);
						FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, GetType(), "AppLifecycleError_TargetWeb_FailedToAddWebPartData");
						return false;
					}
				}
				foreach (SPFeature item2 in SPUserSolutionCollection.EnumerateActiveSolutionFeatures(sPUserSolution, site, sPWeb, ignoreSolutionLevel: true))
				{
					list2.Remove(item2.DefinitionId);
					SPFeatureDefinition sPFeatureDefinition = featureDefinitions[item2.DefinitionId];
					if (!(null != sPFeatureDefinition))
					{
						continue;
					}
					using (SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_CloneFeature(site.ID, base.WebId, item2.DefinitionId, sPUserSolution.SolutionId, base.WebId, (int)item2.SolutionLevel, (int)sPFeatureDefinition.SPFeatureDefinitionContext.SolutionLevel))
					{
						site.SqlSession.ExecuteNonQuery(sPSqlCommand2);
						if (sPSqlCommand2.ReturnValue != 0)
						{
							ULS.SendTraceTag(2154720u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CloneFeature Sql Error {0}. Job: {1} WebUrl: {2} Feature: {3} Product: {4}", sPSqlCommand2.ReturnValue, base.JobId, sPWeb.Url, item2.DefinitionId, text);
							FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, GetType(), "AppLifecycleError_TargetWeb_FeatureClone");
							return false;
						}
					}
					SPFeature sPFeature = new SPFeature(sPFeatureDefinition, null, sPWeb, item2.Version, null);
					IEnumerable<Exception> upgradeExceptions = sPFeature.Upgrade(force: false);
					if (!SPUserSolutionCollection.ValidateFeatureUpgradeSucceeded(sPFeature, upgradeExceptions, out var errorMessage))
					{
						PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_FeatureUpgrade");
						throw new SPException(errorMessage);
					}
				}
				foreach (Guid item3 in list2)
				{
					SPFeatureDefinition featdef = featureDefinitions[item3];
					SPFeatureCollection features = sPWeb.Features;
					features.AddInternal(featdef, null, null, SPFeatureActivateFlags.Activate, force: false, fMarkOnly: false);
				}
				solutionId = sPUserSolution.SolutionId;
			}
			catch (Exception ex)
			{
				string text2 = SPResource.GetString("HostWebSolutionDeploymentError", sPWeb.Url, text, solutionIdFromAppInstanceId, ex.ToString());
				ULS.SendTraceTag(1439710u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text2);
				throw new SPException(text2, ex);
			}
		}
		return true;
	}

	private static bool CleanupPreviousInstallData(SPSite site, Guid webId, Guid? solutionId)
	{
		int num = 0;
		if (solutionId.HasValue)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CleanUpPreviousSolutionInstallData(site.ID, webId, solutionId.Value);
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			num = sPSqlCommand.ReturnValue;
			if (num != 0)
			{
				ULS.SendTraceTag(915038u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_CleanUpPreviousSolutionInstallData Sql Error {0}. SolutionId {1}, WebId {2}", sPSqlCommand.ReturnValue, solutionId, webId);
			}
		}
		if (num != 0)
		{
			return false;
		}
		return true;
	}

	private static Guid GetSolutionIdFromAppInstanceId(SPSite site, Guid webId, Guid appInstanceId)
	{
		using SPWeb web = site.OpenWeb(webId);
		return GetSolutionIdFromAppInstanceId(web, appInstanceId);
	}

	private static Guid GetSolutionIdFromAppInstanceId(SPWeb web, Guid appInstanceId)
	{
		SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
		return appInstance.App.ProductId;
	}

	private static bool Swap(SPSite site, Guid webId, Guid? solutionId)
	{
		int num = -1;
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_ContentDatabase");
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionSwap(site.ID, webId, solutionId.Value))
		{
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			num = sPSqlCommand.ReturnValue;
			if (num != 0)
			{
				ULS.SendTraceTag(915039u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_TargetWebSolutionSwap Sql Error {0}. SolutionId {1}, WebId {2}", sPSqlCommand.ReturnValue, solutionId, webId);
			}
		}
		SPAppInstanceErrorTracker.PopErrorContext();
		if (num != 0)
		{
			return false;
		}
		return true;
	}

	private static bool RollbackSwap(SPSite site, Guid webId, Guid? solutionId)
	{
		int num = -1;
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Transient, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_ContentDatabase");
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_TargetWebSolutionRollbackSwap(site.ID, webId, solutionId.Value))
		{
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			num = sPSqlCommand.ReturnValue;
			if (num != 0)
			{
				ULS.SendTraceTag(2430917u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "proc_TargetWebSolutionRollbackSwap Sql Error {0}. SolutionId {1}, WebId {2}", sPSqlCommand.ReturnValue, solutionId, webId);
			}
		}
		SPAppInstanceErrorTracker.PopErrorContext();
		if (num != 0)
		{
			return false;
		}
		return true;
	}

	private string GetProductTitleFromPackage(SPAppPackage appPackage)
	{
		string result = null;
		if (appPackage.AppManifest != null)
		{
			result = appPackage.AppManifest.Title;
		}
		return result;
	}

	private SPUserSolution GenerateAndActivateUserSolutionFromPackage(SPWeb web, SPAppPackage appPackage, Guid productId, string solutionName, SPSolutionLevel solutionLevel)
	{
		SPUserSolution solution = null;
		string empty = string.Empty;
		if (Guid.Empty.Equals(productId))
		{
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_AppPackageValidation");
			throw SPUtility.GetStandardArgumentException("productId");
		}
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
		using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory(null, "HostSolution"))
		{
			temporaryDirectory.EnsureDirectoryExists();
			Dictionary<string, SPUserSolutionFile> solutionFiles = new Dictionary<string, SPUserSolutionFile>();
			List<SPFeatureAppPart> list = new List<SPFeatureAppPart>();
			foreach (SPAppPart appPart in appPackage.AppParts)
			{
				if (appPart is SPFeatureAppPart item)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				if (1 < list.Count && !appPackage.AppManifest.IsClientSideSolution)
				{
					PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_AppPackageValidation");
					string strMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature", 1, list.Count);
					throw new SPException(strMessage);
				}
				using SHA256Managed sHA256Managed = new SHA256Managed();
				string text = null;
				ExtractFeaturePartsToWsp(list, web, temporaryDirectory, sHA256Managed, productId);
				sHA256Managed.TransformFinalBlock(new byte[0], 0, 0);
				text = Convert.ToBase64String(sHA256Managed.Hash);
				PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					SPUserCodeAppHostWebSolutionPackage sPUserCodeAppHostWebSolutionPackage = new SPUserCodeAppHostWebSolutionPackage(base.AppInstanceId, solutionName, text, temporaryDirectory.FullPath, temporaryDirectory.FullPath, null);
					sPUserCodeAppHostWebSolutionPackage.IsClientSideSolution = IsClientSideSolution;
					sPUserCodeAppHostWebSolutionPackage.Load();
					solution = sPUserCodeAppHostWebSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, solutionLevel, null, web, formatSolutionFiles: true, out solutionFiles);
					PopErrorFromContext();
				}
				else
				{
					SPUserCodeSolutionPackage sPUserCodeSolutionPackage = new SPUserCodeAppHostWebSolutionPackage(base.AppInstanceId, solutionName, text, temporaryDirectory.FullPath, temporaryDirectory.FullPath, null);
					sPUserCodeSolutionPackage.Load();
					solution = sPUserCodeSolutionPackage.GetSolutionFromPackage(SPFeatureDefinitionScope.Web, solutionLevel, null, web, formatSolutionFiles: true, out solutionFiles);
					PopErrorFromContext();
				}
			}
			SPUserCodeSolutionPackage.AddToSolutionsTable(web.Site, solution, empty, -1, solutionFiles);
		}
		PopErrorFromContext();
		PushContentDBErrorToContext();
		SPUserSolutionCollection sPUserSolutionCollection = new SPUserSolutionCollection(web, solutionLevel);
		SPUserSolution result = sPUserSolutionCollection[productId];
		PopErrorFromContext();
		return result;
	}

	private void ExtractFeaturePartsToWsp(List<SPFeatureAppPart> featureAppParts, SPWeb web, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId)
	{
		using Stream stream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
		xmlWriterSettings.Indent = true;
		using (XmlWriter xmlWriter = XmlWriter.Create(stream, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument(standalone: true);
			xmlWriter.WriteStartElement("Solution", "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("SolutionId", productId.ToString());
			xmlWriter.WriteAttributeString("SharePointProductVersion", "15.0");
			xmlWriter.WriteStartElement("FeatureManifests", "http://schemas.microsoft.com/sharepoint/");
			foreach (SPFeatureAppPart featureAppPart in featureAppParts)
			{
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, base.AppInstanceId);
				string value = ExtractFeaturePartToWsp(featureAppPart, wspTempDir, sha, productId, appInstance);
				xmlWriter.WriteStartElement("FeatureManifest", "http://schemas.microsoft.com/sharepoint/");
				xmlWriter.WriteAttributeString("Location", value);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		stream.Seek(0L, SeekOrigin.Begin);
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
		using (Stream dest = File.Create(wspTempDir.ConvertRelativePathToFullPath("manifest.xml")))
		{
			CopyStream(sha, stream, dest);
		}
		PopErrorFromContext();
	}

	private void ValidateAppPartFeatureXsd(PackagePart appPart, Guid featureGuid)
	{
		using Stream input = appPart.GetStream();
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		SPSolutionPackage.FeatureXmlValidationCallback featureXmlValidationCallback = new SPSolutionPackage.FeatureXmlValidationCallback(appPart.Uri.ToString(), featureGuid);
		PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
		SPUtility.XsdValidateXml(xmlTextReader, appPart.Uri.ToString(), ValidationXsdPath, null, featureXmlValidationCallback.XmlValidationCallBack);
		PopErrorFromContext();
	}

	private string ExtractFeaturePartToWsp(SPFeatureAppPart featureAppPart, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId, SPAppInstance appInstance)
	{
		ValidateAppPartFeatureXsd(featureAppPart.FeatureFile, Guid.Empty);
		XmlDocument xmlDocument = new XmlDocument();
		using (Stream input = featureAppPart.GetStream())
		{
			using XmlReader reader = XmlReader.Create(input);
			xmlDocument.Load(reader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement.HasChildNodes)
		{
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
			throw new SPException(SPResource.GetString("HostWebFeatureXmlCannotHaveChildren"));
		}
		string text = SPUtility.XmlGetAttrVal(documentElement, "Id");
		if (!Guid.TryParse(text, out var result))
		{
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
			throw new SPException(SPResource.GetString("IllegalFeatureIdentifier", text, featureAppPart.PathUri.ToString()));
		}
		string text2 = result.ToString("D");
		string text3 = Path.Combine(text2, "feature.xml");
		string path = wspTempDir.ConvertRelativePathToFullPath(text3);
		if (!SPUtility.IsSafeSetupPath(text3, allowExtChar: true))
		{
			ULS.SendTraceTag(2360657u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid feature.xml setup path {0} ", text3);
			PushErrorToContext(SPAppInstanceErrorType.App, "AppLifecycleError_TargetWeb_WebValidation");
			throw new SPException(SPResource.GetString("InvalidFileName", text3));
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
		xmlWriterSettings.Indent = true;
		using Stream stream = new MemoryStream();
		using (XmlWriter xmlWriter = XmlWriter.Create(stream, xmlWriterSettings))
		{
			xmlWriter.WriteStartDocument(standalone: true);
			xmlWriter.WriteStartElement("Feature", "http://schemas.microsoft.com/sharepoint/");
			if (documentElement.Attributes != null)
			{
				foreach (XmlAttribute attribute in documentElement.Attributes)
				{
					xmlWriter.WriteAttributeString(attribute.Name, attribute.Value);
				}
			}
			xmlWriter.WriteStartElement("ElementManifests", "http://schemas.microsoft.com/sharepoint/");
			if (featureAppPart.HasElementManifests())
			{
				Dictionary<string, PackagePart> elementManifests = featureAppPart.GetElementManifests();
				foreach (PackagePart value3 in elementManifests.Values)
				{
					string wspRelativePath = ExtractElementPartToWsp(value3, wspTempDir, sha, productId, appInstance, result, text2);
					string value = ConvertWspRelativePathToFeatureRelative(text2, wspRelativePath);
					xmlWriter.WriteStartElement("ElementManifest", "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("Location", value);
					xmlWriter.WriteEndElement();
				}
			}
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && IsClientSideSolution && featureAppPart.HasElementFiles())
			{
				Dictionary<string, PackagePart> fileManifests = featureAppPart.GetFileManifests();
				foreach (PackagePart value4 in fileManifests.Values)
				{
					string wspRelativePath2 = ExtractElementFilePartToWsp(value4, wspTempDir, sha, text2);
					string value2 = ConvertWspRelativePathToFeatureRelative(text2, wspRelativePath2);
					xmlWriter.WriteStartElement("ElementFile", "http://schemas.microsoft.com/sharepoint/");
					xmlWriter.WriteAttributeString("Location", value2);
					xmlWriter.WriteEndElement();
				}
			}
			if (featureAppPart.DefaultResources != null)
			{
				PackagePart defaultResources = featureAppPart.DefaultResources;
				AddResourceFileToFeature(defaultResources, wspTempDir, sha, text2, xmlWriter);
			}
			Dictionary<int, PackagePart> resourcesFiles = featureAppPart.ResourcesFiles;
			if (resourcesFiles != null)
			{
				foreach (PackagePart value5 in resourcesFiles.Values)
				{
					AddResourceFileToFeature(value5, wspTempDir, sha, text2, xmlWriter);
				}
			}
			xmlWriter.WriteEndElement();
			if (IsClientSideSolution && featureAppPart.HasElementUpgradeActions())
			{
				xmlWriter.WriteStartElement("UpgradeActions", "http://schemas.microsoft.com/sharepoint/");
				Dictionary<string, PackagePart> upgradeActionManifests = featureAppPart.GetUpgradeActionManifests();
				foreach (PackagePart value6 in upgradeActionManifests.Values)
				{
					using Stream stream2 = value6.GetStream();
					using TextReader textReader = new StreamReader(stream2);
					xmlWriter.WriteRaw(textReader.ReadToEnd());
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		stream.Seek(0L, SeekOrigin.Begin);
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		using (Stream dest = File.Create(path))
		{
			CopyStream(sha, stream, dest);
		}
		PopErrorFromContext();
		return text3;
	}

	private string ExtractElementPartToWsp(PackagePart elementPart, TemporaryDirectory wspTempDir, SHA256Managed sha, Guid productId, SPAppInstance appInstance, Guid featureId, string featureWspRelativeDirectory)
	{
		ValidateAppPartFeatureXsd(elementPart, featureId);
		string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(elementPart.Uri);
		string text;
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			if (IsClientSideSolution)
			{
				text = Path.Combine(featureWspRelativeDirectory, localPathFromPathUri);
			}
			else
			{
				string fileName = Path.GetFileName(localPathFromPathUri);
				text = Path.Combine(featureWspRelativeDirectory, fileName);
			}
		}
		else
		{
			string fileName2 = Path.GetFileName(localPathFromPathUri);
			text = Path.Combine(featureWspRelativeDirectory, fileName2);
		}
		string text2 = ExtractToWspLocation(sha, elementPart, wspTempDir, text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(text2))
		{
			xmlDocument.Load(reader);
		}
		using Stream stream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
		xmlWriterSettings.Indent = true;
		using (XmlWriter w = XmlWriter.Create(stream, xmlWriterSettings))
		{
			xmlDocument.WriteTo(w);
		}
		stream.Seek(0L, SeekOrigin.Begin);
		PushErrorToContext(SPAppInstanceErrorType.Configuration, "AppLifecycleError_Common_FileSystem");
		using (Stream dest = File.Create(text2))
		{
			CopyStream(sha, stream, dest);
		}
		PopErrorFromContext();
		return text;
	}

	private string ExtractElementFilePartToWsp(PackagePart elementPart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureWspRelativeDirectory)
	{
		string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(elementPart.Uri);
		string text = Path.Combine(featureWspRelativeDirectory, localPathFromPathUri);
		ExtractToWspLocation(sha, elementPart, wspTempDir, text);
		return text;
	}

	private string ExtractResourceFileToWsp(PackagePart resourcePart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureFolderWspRelativeDirectory)
	{
		string localPathFromPathUri = SPPackageUtility.GetLocalPathFromPathUri(resourcePart.Uri);
		string path = Path.Combine("Resources", Path.GetFileName(localPathFromPathUri));
		string text = Path.Combine(featureFolderWspRelativeDirectory, path);
		ExtractToWspLocation(sha, resourcePart, wspTempDir, text);
		return text;
	}

	private void AddResourceFileToFeature(PackagePart resourcePart, TemporaryDirectory wspTempDir, SHA256Managed sha, string featureFolderWspRelativeDirectory, XmlWriter featureXmlWriter)
	{
		string wspRelativePath = ExtractResourceFileToWsp(resourcePart, wspTempDir, sha, featureFolderWspRelativeDirectory);
		string value = ConvertWspRelativePathToFeatureRelative(featureFolderWspRelativeDirectory, wspRelativePath);
		featureXmlWriter.WriteStartElement("ElementFile", "http://schemas.microsoft.com/sharepoint/");
		featureXmlWriter.WriteAttributeString("Location", value);
		featureXmlWriter.WriteEndElement();
	}

	private static void AddWebPartFileImportFiles(SPWeb web, SPFeatureDefinition def, Guid solutionId, Guid featureId, SPUserSolutionWebPartData solutionWebPartData)
	{
		SPElementDefinitionCollection elementDefinitions = def.GetElementDefinitions(web.Locale);
		if (elementDefinitions == null)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			if (item is SPClientWebPartElement clientWebPartElement)
			{
				AddClientWebPartFileImportFile(clientWebPartElement, solutionId, featureId, solutionWebPartData);
			}
		}
	}

	private static void AddClientWebPartFileImportFile(SPClientWebPartElement clientWebPartElement, Guid solutionId, Guid featureId, SPUserSolutionWebPartData solutionWebPartData)
	{
		string text = null;
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		xmlWriterSettings.Indent = true;
		using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
		{
			xmlWriter.WriteStartElement("webPart", "http://schemas.microsoft.com/WebPart/v3");
			xmlWriter.WriteStartElement("metaData", "http://schemas.microsoft.com/WebPart/v3");
			xmlWriter.WriteStartElement("type", "http://schemas.microsoft.com/WebPart/v3");
			xmlWriter.WriteAttributeString("name", typeof(ClientWebPart).AssemblyQualifiedName);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement("data", "http://schemas.microsoft.com/WebPart/v3");
			xmlWriter.WriteStartElement("properties", "http://schemas.microsoft.com/WebPart/v3");
			string name = clientWebPartElement.Name;
			Utility.WriteWebPartFileProperty(xmlWriter, "FeatureId", featureId.ToString());
			Utility.WriteWebPartFileProperty(xmlWriter, "WebPartName", name);
			string title = clientWebPartElement.Title;
			string description = clientWebPartElement.Description;
			Utility.WriteWebPartFileProperty(xmlWriter, "Title", string.IsNullOrEmpty(title) ? name : title);
			Utility.WriteWebPartFileProperty(xmlWriter, "Description", string.IsNullOrEmpty(description) ? name : description);
			Utility.WriteWebPartFileProperty(xmlWriter, "ProductId", solutionId.ToString());
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		text = new StreamReader(memoryStream).ReadToEnd();
		solutionWebPartData.AddWebPartImportFile(text);
	}

	private static string ConvertWspRelativePathToFeatureRelative(string featureFolderWspRelativeDirectory, string wspRelativePath)
	{
		string text = null;
		if (wspRelativePath.StartsWith(featureFolderWspRelativeDirectory, StringComparison.OrdinalIgnoreCase))
		{
			text = wspRelativePath.Substring(featureFolderWspRelativeDirectory.Length);
			return text.TrimStart('\\');
		}
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_TargetWeb_WebValidation");
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureElementNotUnderFeaturesPath"));
	}

	private static string ExtractToWspLocation(SHA256Managed sha, PackagePart packagePart, TemporaryDirectory wspTempDir, string destWspRelative)
	{
		if (!SPUtility.IsSafeSetupPath(destWspRelative, allowExtChar: true))
		{
			ULS.SendTraceTag(2360658u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Invalid feature element file setup path {0} ", destWspRelative);
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_TargetWeb_WebValidation");
			throw new SPException(SPResource.GetString("InvalidFileName", destWspRelative));
		}
		SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.Configuration, typeof(SPTargetWebDeploymentGroup), "AppLifecycleError_Common_FileSystem");
		string text = wspTempDir.ConvertRelativePathToFullPath(destWspRelative);
		using (Stream src = packagePart.GetStream())
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			using FileStream dest = File.Create(text);
			CopyStream(sha, src, dest);
		}
		SPAppInstanceErrorTracker.PopErrorContext();
		return text;
	}

	private static void CopyStream(SHA256Managed sha, Stream src, Stream dest)
	{
		int num = 256;
		byte[] array = new byte[num];
		for (int num2 = src.Read(array, 0, num); num2 > 0; num2 = src.Read(array, 0, num))
		{
			sha.TransformBlock(array, 0, array.Length, array, 0);
			dest.Write(array, 0, num2);
		}
	}
}
