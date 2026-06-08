using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceProcess;
using Microsoft.Office.InfoPath.Server.Cmdlet;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Administration;

[Guid("543DD7B9-6E48-438d-86D8-100000000000")]
public sealed class FormTemplateCollection : SPPersistedChildCollection<FormTemplate>, IBackupRestoreConfiguration, IBackupRestore
{
	public enum UpgradeType
	{
		Gradual,
		Overwrite,
		OverwriteNoVersionCheck
	}

	internal enum DeploymentOperation
	{
		Upload,
		Upgrade,
		Remove
	}

	internal const int VersionsToBeSupported = 3;

	private static readonly Guid Id = new Guid("28420c4f-fee4-4151-8e3e-2096e1a4b3bc");

	internal SPFarm Farm => (SPFarm)((SPPersistedObjectCollection<FormTemplate>)(object)this).Parent;

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormTemplatesName);
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestoreConfiguration.CanBackupRestoreAsConfiguration
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	[Obsolete("Not for public consumption. Use FormService.GetLocal().FormTemplates instead.")]
	public FormTemplateCollection()
		: base((SPPersistedObject)(object)SPFarm.Local)
	{
	}

	internal FormTemplateCollection(SPFarm farm)
		: base((SPPersistedObject)(object)farm)
	{
	}

	internal FormTemplate ItemByFormId(Uri formId)
	{
		SPPersistedObject val = Farm.GetObject(FormTemplate.NormalizeTemplateName(formId.ToString()), ((SPPersistedObject)Farm).Id, typeof(FormTemplate));
		return val as FormTemplate;
	}

	public FormTemplate Item(string templateName)
	{
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null && item.FormId.Equals(templateName, StringComparison.OrdinalIgnoreCase))
			{
				return Item(((SPPersistedObject)item).Id);
			}
		}
		return null;
	}

	public FormTemplate Item(Guid templateId)
	{
		return ((SPPersistedObjectCollection<FormTemplate>)(object)this).GetValue<FormTemplate>(templateId);
	}

	public FormTemplate Item(FileInfo fileInfo)
	{
		if (fileInfo == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("fileInfo");
		}
		if (fileInfo.Length == 0)
		{
			return null;
		}
		return ItemFromFile(fileInfo.FullName);
	}

	public FormTemplate ItemFromFile(string filePath)
	{
		try
		{
			SolutionInformation solutionInformation = FormTemplate.GetSolutionInformation(filePath);
			return ItemByFormId(solutionInformation.Name);
		}
		catch (InfoPathException)
		{
		}
		return null;
	}

	internal FormTemplate TryGetFormTemplate(SPSite site, string fileName)
	{
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if (!item.WorkflowEnabled && item.OriginalFileName.Equals(fileName, StringComparison.OrdinalIgnoreCase) && item.IsActivatedOnSite(site))
			{
				return item;
			}
		}
		return null;
	}

	public void ReconvertAll()
	{
		InternalReconvertAll(null);
	}

	internal void InternalReconvertAll(UpdateFormTemplateCmdlet cmdlet)
	{
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			FormsMaintenanceJobDefinition.EnsureJob(Farm);
		}
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionReconvertAll);
		List<Guid> list = new List<Guid>();
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
			{
				list.Add(((SPPersistedObject)item).Id);
			}
		}
		foreach (Guid item2 in list)
		{
			MarkFormForReconversion(Item(item2));
		}
		int count = list.Count;
		int num = 0;
		foreach (Guid item3 in list)
		{
			num++;
			FormTemplate formTemplate = Item(item3);
			try
			{
				ReconvertForm(formTemplate);
			}
			catch (SPConcurrencyException)
			{
				ULS.SendTraceTag(1832006455u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Concurrency exception during ReconvertAll for template {0} ({1})", formTemplate.OriginalFileName, formTemplate.FormId);
			}
			catch (Exception exception)
			{
				if (UserMessages.IsFatalException(exception))
				{
					throw;
				}
				ULS.SendTraceTag(1832006456u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Exception during ReconvertAll for template {0} ({1})", formTemplate.OriginalFileName, formTemplate.FormId);
			}
			cmdlet?.ReportConvertProgress(100 * num / count);
		}
		FormsMaintenanceJobDefinition.EnsureOneTimeJob(Farm);
	}

	internal static void MarkFormForReconversion(FormTemplate formTemplate)
	{
		try
		{
			if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null || formTemplate.CurrentState == FormTemplate.InternalStates.ReconversionScheduled || formTemplate.CurrentState == FormTemplate.InternalStates.ReconversionInProgress)
			{
				return;
			}
			foreach (FormTemplate.TemplateInformation value in formTemplate.SolutionVersions.Values)
			{
				value.ConversionStatus = ConversionStatus.Pending;
			}
			formTemplate.CurrentState = FormTemplate.InternalStates.ReconversionScheduled;
			((SPPersistedObject)formTemplate).Update(true);
		}
		catch (SPConcurrencyException)
		{
			ULS.SendTraceTag(1832006457u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Encountered SPConcurrencyException while updating conversion status for form template for template {0} ({1}), ignoring.", formTemplate.OriginalFileName, formTemplate.FormId);
		}
	}

	internal void ReconvertForm(FormTemplate formTemplate)
	{
		if (formTemplate.CurrentState != FormTemplate.InternalStates.ReconversionScheduled)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", formTemplate.OriginalFileName);
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Convert", formTemplate.FormId, dictionary2);
		formTemplate.CurrentState = FormTemplate.InternalStates.ReconversionInProgress;
		try
		{
			((SPPersistedObject)formTemplate).Update(true);
		}
		catch (SPConcurrencyException)
		{
			ULS.SendTraceTag(1832006497u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Skipping reconvert due update failure for {0}", formTemplate.FormId);
			return;
		}
		ULS.SendWatsonOnExceptionTag(1832006498u, ULSCat.msoulscat_formservices_runtime, "ReconvertAll failed with unhandled exception", fRethrowException: false, delegate
		{
			foreach (FormTemplate.TemplateInformation value in formTemplate.SolutionVersions.Values)
			{
				value.Reconvert();
			}
		}, delegate
		{
			TryMarkingBroken(formTemplate);
		}, null);
		if (formTemplate.CurrentState != FormTemplate.InternalStates.Broken)
		{
			formTemplate.CurrentState = ((formTemplate.GetLatestVersion().ConversionStatus == ConversionStatus.Normal) ? FormTemplate.InternalStates.Operational : FormTemplate.InternalStates.ReconversionFailed);
			((SPPersistedObject)formTemplate).Update(true);
		}
	}

	public void UploadFormTemplate(string solutionPath)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionUploadFormTemplate);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (!TryAdd(solutionPath, out var converterLog))
		{
			if (converterLog.Failed())
			{
				throw new ConverterException(converterLog, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorUnsupportedXsn));
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUnsupportedXsn);
		}
	}

	internal static bool IsDeploymentDefinitionPresentForSolution(SPSolution solution)
	{
		string value = (((SPPersistedObject)(object)solution == (SPPersistedObject)null) ? "job-solution-deployment" : ("job-solution-deployment-" + solution.Name));
		SPService timerService = (SPService)(object)solution.Farm.TimerService;
		foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)timerService.JobDefinitions)
		{
			if (((SPPersistedObject)item).Name.StartsWith(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveFormTemplate(FormTemplate formTemplate)
	{
		PrepareUndeploy(formTemplate);
		Remove(formTemplate);
	}

	public static ConverterMessageCollection VerifyFormTemplate(string solutionPath)
	{
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Test", solutionPath);
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionVerifyFormTemplate);
		ConverterLog converterLog = null;
		VerifyFormTemplateInternal(solutionPath, out converterLog);
		return new ConverterMessageCollection(converterLog, filterForDesignChecker: false);
	}

	public void UpgradeFormTemplate(string solutionPath, UpgradeType upgradeType)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionUpgradeFormTemplate);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSNUMFORMTEMPLATEUPGRADES);
		if (upgradeType != UpgradeType.Gradual)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSFORMUPGRADETYPE);
		}
		if (!TryUpgradeFormTemplate(solutionPath, upgradeType, out var converterLog))
		{
			if (converterLog.Failed())
			{
				throw new ConverterException(converterLog, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorUnsupportedXsn));
			}
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUnsupportedXsn);
		}
	}

	private bool TryUpgradeFormTemplate(string solutionPath, UpgradeType upgradeType, out ConverterLog converterLog)
	{
		converterLog = null;
		FilePathUtils.VerifySolutionFileName(solutionPath);
		if (string.IsNullOrEmpty(solutionPath) || !File.Exists(solutionPath))
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorFileNotFound), new object[1] { string.IsNullOrEmpty(solutionPath) ? string.Empty : solutionPath }));
		}
		SolutionInformation solutionInformation = FormTemplate.GetSolutionInformation(solutionPath);
		FormTemplate formTemplate = ItemByFormId(solutionInformation.Name);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorUpgradeFormNotDeployed), new object[1] { solutionInformation.Name }));
		}
		if (!formTemplate.InternallyDeployed)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorUpgradeFormNotDeployed), new object[1] { solutionInformation.Name }));
		}
		if (string.Compare(Path.GetFileName(solutionPath), formTemplate.OriginalFileName, StringComparison.OrdinalIgnoreCase) != 0)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeFormNameNotSame, formTemplate.OriginalFileName);
		}
		if (WspOperationInProgress(formTemplate, out var wspName))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorDeploymentPending, formTemplate.OriginalFileName, wspName);
		}
		if (upgradeType != UpgradeType.OverwriteNoVersionCheck)
		{
			VerifyUpgradeVersionInFormTemplate(solutionInformation.Version, formTemplate);
		}
		VerifyFormTemplateInternal(solutionPath, out var converterLog2);
		if (converterLog2.Failed())
		{
			converterLog = converterLog2;
			return false;
		}
		solutionInformation = FormTemplate.ValidateSolutionForFarm(solutionPath, formTemplate.OriginalFileName);
		List<FormTemplate.UpgradeVersionEntry> list = new List<FormTemplate.UpgradeVersionEntry>();
		if (upgradeType == UpgradeType.Gradual)
		{
			foreach (FormTemplate.TemplateInformation value in formTemplate.SolutionVersions.Values)
			{
				if (value != null)
				{
					list.Add(new FormTemplate.UpgradeVersionEntry(value));
				}
			}
		}
		list.Add(new FormTemplate.UpgradeVersionEntry(solutionInformation.Version, solutionPath));
		using (TemporaryFolder temporaryFolder = TemporaryFolder.Create())
		{
			string physicalSolutionName;
			string text = CreateUpgradeWsp(Farm, solutionPath, formTemplate, upgradeType, temporaryFolder.Location, out physicalSolutionName);
			SPSolution sPSolution = GetSPSolution(formTemplate);
			if ((SPPersistedObject)(object)sPSolution == (SPPersistedObject)null)
			{
				throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorUpgradeFormNotDeployed), new object[1] { solutionInformation.Name }));
			}
			if (upgradeType != UpgradeType.OverwriteNoVersionCheck)
			{
				formTemplate.UpgradeConfigure(list);
			}
			else
			{
				formTemplate.LatestVersionAvailable();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("OriginalFileName", formTemplate.OriginalFileName);
			dictionary.Add("SolutionName", sPSolution.Name);
			Dictionary<string, string> dictionary2 = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Upgrade", formTemplate.FormId, dictionary2);
			if (UseLocalDeployment(DeploymentOperation.Upgrade))
			{
				ULS.SendTraceTag(1832006502u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:TryUpgradeFormTemplate Starting local (farm of {0} WFEs) upgrade of FormTemplate: {1} ({2}) using SPSolution:{3} ({4})", ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)Farm.Services).GetValue<SPWebService>("")).Instances).Count, formTemplate.FormId, formTemplate.OriginalFileName, sPSolution.Name, ((SPPersistedObject)sPSolution).Id);
				sPSolution.Upgrade(text);
				formTemplate.CurrentState = FormTemplate.InternalStates.UpgradeSolutionUpload;
				formTemplate.UpgradeUploadFinished();
				FormsUpgradeJobDefinition.EnsureOneTimeJob(formTemplate);
			}
			else
			{
				ULS.SendTraceTag(1832006503u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:TryUpgradeFormTemplate Starting asynchronous (farm of {0} WFEs) upgrade of FormTemplate: {1} ({2}) using SPSolution:{3} ({4})", ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)Farm.Services).GetValue<SPWebService>("")).Instances).Count, formTemplate.FormId, formTemplate.OriginalFileName, sPSolution.Name, ((SPPersistedObject)sPSolution).Id);
				formTemplate.CurrentState = FormTemplate.InternalStates.UpgradeSolutionUpload;
				((SPPersistedObject)formTemplate).Update();
				sPSolution.Upgrade(text, DateTime.Now);
				FormsUpgradeJobDefinition.EnsureOneTimeJob(formTemplate);
			}
		}
		return true;
	}

	private static bool WspOperationInProgress(FormTemplate existingTemplate, out string wspName)
	{
		SPSolution sPSolution = GetSPSolution(existingTemplate);
		if ((SPPersistedObject)(object)sPSolution == (SPPersistedObject)null)
		{
			wspName = string.Empty;
			return false;
		}
		wspName = sPSolution.Name;
		return sPSolution.JobExists;
	}

	internal static bool VerifyFormTemplateInternal(string solutionPath, out ConverterLog converterLog)
	{
		if (!Path.IsPathRooted(solutionPath))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorAbsolutePathRequired);
		}
		ConversionContext context = ConversionContext.AdminVerificationContext();
		byte[] convertedData;
		return InstalledSolutions.VerifySolution(solutionPath, context, out converterLog, out convertedData);
	}

	internal static SPSolution GetSPSolution(FormTemplate formTemplate)
	{
		SPSolution result = null;
		foreach (SPSolution item in (SPPersistedObjectCollection<SPSolution>)(object)((SPPersistedObject)formTemplate).Farm.Solutions)
		{
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null && item.SolutionId == formTemplate.SolutionId)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private static void VerifyUpgradeVersionInFormTemplate(string upgradeVersion, FormTemplate formTemplate)
	{
		if (string.IsNullOrEmpty(upgradeVersion))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeNoVersion);
		}
		foreach (FormTemplate.TemplateInformation value in formTemplate.SolutionVersions.Values)
		{
			if (SolutionInformation.VersionStringComparer.Compare(upgradeVersion, value.Version) == 0)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeVersionSame);
			}
			if (SolutionInformation.VersionStringComparer.Compare(upgradeVersion, value.Version) != 1)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeVersionNotLargest);
			}
		}
	}

	internal static bool UseLocalDeployment(DeploymentOperation operation)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected I4, but got Unknown
		bool flag = false;
		switch (operation)
		{
		case DeploymentOperation.Upload:
			if ((int)SPServer.LocalServerRole == 3 && !IsAdminServiceRunningOnLocalBox())
			{
				ULS.SendTraceTag(7905541u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				flag = true;
			}
			else
			{
				flag = false;
			}
			break;
		case DeploymentOperation.Upgrade:
			flag = false;
			break;
		case DeploymentOperation.Remove:
			flag = false;
			break;
		}
		ULS.SendTraceTag(1832006504u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplate.UseLocalDeployment (operation={0}) = {1}, LocalServerRole={2}, TimerService.Instance.Count={3}", (int)operation, flag ? "TRUE" : "FALSE", (int)SPServer.LocalServerRole, ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null) ? "<Null>" : ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count.ToString(CultureInfo.InvariantCulture));
		return flag;
	}

	internal static bool IsAdminServiceRunningOnLocalBox()
	{
		using ServiceController serviceController = new ServiceController("SPAdminV4");
		return serviceController.Status == ServiceControllerStatus.Running;
	}

	internal bool TryAdd(string solutionPath, out ConverterLog converterLog)
	{
		ULS.SendTraceTag(1832006505u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Start - FormTemplate.TryAdd (pair trace is present only for success case). XSN path:{0}.", solutionPath);
		converterLog = null;
		InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSHOWINCATALOGNO);
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		if (solutionPath == null)
		{
			throw new ArgumentNullException("solutionPath");
		}
		FilePathUtils.VerifySolutionFileName(solutionPath);
		if (!File.Exists(solutionPath))
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorFileNotFound), new object[1] { solutionPath }));
		}
		SolutionInformation solutionInformation = FormTemplate.GetSolutionInformation(solutionPath);
		if (string.IsNullOrEmpty(solutionInformation.Version))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeNoVersion);
		}
		FormTemplate formTemplate = Item(solutionInformation.Name.ToString());
		if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
		{
			throw new DuplicateTemplateException(formTemplate.FormId);
		}
		ConverterLog converterLog2 = new ConverterLog();
		InstalledSolutions.DetectDuplicateFileNames(converterLog2, Path.GetFileName(solutionPath), failOnConflict: true);
		if (!converterLog2.Failed())
		{
			VerifyFormTemplateInternal(solutionPath, out converterLog2);
		}
		converterLog = converterLog2;
		if (converterLog2.Failed())
		{
			return false;
		}
		using (TemporaryFolder temporaryFolder = TemporaryFolder.Create())
		{
			FormTemplate formTemplate2 = null;
			string physicalSolutionName;
			Guid finalFeatureId;
			string text = CreateWsp(Farm, solutionPath, temporaryFolder.Location, out physicalSolutionName, out finalFeatureId);
			EnsureNoExisitngFeature(finalFeatureId);
			SPSolution solution = Farm.Solutions.Add(text);
			if ((SPPersistedObject)(object)solution == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1832006506u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection.TryAdd: added SPSolution = NULL");
			}
			else
			{
				ULS.SendTraceTag(1832006507u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection.TryAdd: added SPSolution id={0}, SolutionFile={1}, source file name: {2}", ((SPPersistedObject)solution).Id.ToString(), ((SPPersistedObject)(object)solution.SolutionFile == (SPPersistedObject)null) ? "NULL" : ((SPPersistedObject)solution.SolutionFile).Name, Path.GetFileName(text));
			}
			try
			{
				ULS.SendTraceTag(1832006508u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection.TryAdd: Creating FormTemplate object for SolutionId:{0}, XSN file :{1}.", solution.SolutionId, solutionPath);
				formTemplate2 = FormTemplate.Create((SPPersistedObject)(object)Farm, solutionPath, globallyAvailable: false, createFormCTT: true, null, solution.SolutionId, finalFeatureId, physicalSolutionName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1832006509u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection.TryAdd: creation of FormTemplate failed with exception: {0}", ex.Message);
				try
				{
					ULS.SendTraceTag(1832006510u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection.TryAdd: removing SPSolution after failure to create FormTemplate");
					((SPPersistedChildCollection<SPSolution>)(object)Farm.Solutions).Remove(((SPPersistedObject)solution).Id);
				}
				catch (NullReferenceException)
				{
				}
				if ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null)
				{
					((SPPersistedObject)formTemplate2).Delete();
				}
				if (ex is ConverterException ex3)
				{
					converterLog = ex3.ConverterLog;
					return false;
				}
				throw;
			}
			ULS.SendWatsonOnExceptionTag(1832006511u, ULSCat.msoulscat_formservices_deployment, "TryAdd failed with unhandled exception", fRethrowException: true, delegate
			{
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0090: Expected I4, but got Unknown
				if (UseLocalDeployment(DeploymentOperation.Upload))
				{
					ULS.SendTraceTag(1832006512u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Starting local deployment of solution:{0}", formTemplate2.FormId);
					solution.DeployLocal(true, false);
					if (!solution.Deployed)
					{
						SPSolutionOperationResult lastOperationResult = solution.LastOperationResult;
						ULS.SendTraceTag(1832006513u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:Add - Marking solution as broken.- Local deployment of solution:{0}, result of WSS solution deployment:{1}.", formTemplate2.FormId, (int)lastOperationResult);
						TryMarkingBroken(formTemplate2);
					}
					Guid id = ((SPPersistedObject)formTemplate2).Id;
					((SPPersistedObject)formTemplate2).Uncache();
					formTemplate2 = Item(id);
				}
				else
				{
					ULS.SendTraceTag(1832006514u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:Add Starting asynchronous farm ({0} WFEs) deployment of FormTemplate: {1} ({2}) using SPSolution:{3} ({4})", ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)Farm.Services).GetValue<SPWebService>("")).Instances).Count, formTemplate2.FormId, formTemplate2.OriginalFileName, solution.Name, ((SPPersistedObject)solution).Id);
					solution.Deploy(DateTime.Now, true, false);
				}
			}, delegate(Exception e)
			{
				if ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1832006515u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormTemplateCollection:Add {0} failed. Exception: {1}", formTemplate2.FormId, e.ToString());
					((SPPersistedObject)formTemplate2).Delete();
				}
			}, null);
			ULS.SendTraceTag(1832006516u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:Add done for FormTemplate (FormId={0} ({2}), SPPersistedObjectVersion={1}). FormTemplate.Status={3}", ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null) ? formTemplate2.FormId : "NULL", ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null) ? ((SPPersistedObject)formTemplate2).Version.ToString(CultureInfo.InvariantCulture) : "NULL", ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null) ? formTemplate2.OriginalFileName : "NULL", (int)(((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null) ? formTemplate2.FormTemplateStatus : FormTemplate.FormTemplateState.Error));
			if ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("OriginalFileName", formTemplate2.OriginalFileName);
				dictionary.Add("SolutionPath", solutionPath);
				Dictionary<string, string> dictionary2 = dictionary;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Install", formTemplate2.FormId, dictionary2);
			}
		}
		ULS.SendTraceTag(1832006517u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Succeeded - FormTemplate.TryAdd for XSN file: {0}, current FormTemplateCollection.Count={1}", solutionPath, ((SPPersistedObjectCollection<FormTemplate>)(object)this).Count);
		return true;
	}

	private void EnsureNoExisitngFeature(Guid featureId)
	{
		SPFeatureDefinition val = Farm.FeatureDefinitions[featureId];
		if (!((SPPersistedObject)(object)val == (SPPersistedObject)null))
		{
			if (val.RootDirectory.IndexOf("FT-01-", StringComparison.OrdinalIgnoreCase) != -1)
			{
				ULS.SendTraceTag(1832006518u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Found XSN feature with ID:{0} at {1}. Preparing to remove before deploying new XSN.", featureId, val.RootDirectory);
				((SPPersistedObject)val).Delete();
				ULS.SendTraceTag(1832006519u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "XSN feature with ID:{0} removed.", featureId);
			}
			else
			{
				ULS.SendTraceTag(1832006520u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Found unknown feature with ID:{0} at {1}. Preparing to remove before deploying new XSN.", featureId, val.RootDirectory);
				((SPPersistedObject)val).Delete();
				ULS.SendTraceTag(1832006521u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Unknown feature with ID:{0} removed.", featureId);
			}
		}
	}

	private void Remove(FormTemplate formTemplate)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		SPSolution solution = GetSPSolution(formTemplate);
		if ((SPPersistedObject)(object)solution == (SPPersistedObject)null)
		{
			((SPPersistedObject)formTemplate).Delete();
			return;
		}
		try
		{
			formTemplate.CurrentState = FormTemplate.InternalStates.SolutionDeleting;
			((SPPersistedObject)formTemplate).Update(true);
		}
		catch (SPConcurrencyException)
		{
			TryMarkingBroken(formTemplate);
		}
		if ((int)solution.DeploymentState != 0)
		{
			ULS.SendWatsonOnExceptionTag(1832006704u, ULSCat.msoulscat_formservices_runtime, "LoadDocumentAndPlayEventLog failed with unhandled exception", fRethrowException: true, delegate
			{
				if (UseLocalDeployment(DeploymentOperation.Remove))
				{
					ULS.SendTraceTag(1832006705u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:Remove Starting local (farm of {0} WFEs) removal of FormTemplate: {1} ({2}) using SPSolution:{3} ({4})", ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)Farm.Services).GetValue<SPWebService>("")).Instances).Count, formTemplate.FormId, formTemplate.OriginalFileName, solution.Name, ((SPPersistedObject)solution).Id);
					solution.RetractLocal();
				}
				else
				{
					ULS.SendTraceTag(1832006706u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "FormTemplateCollection:Remove Starting asynchronous (farm of {0} WFEs) removal of FormTemplate: {1} ({2}) using SPSolution:{3} ({4})", ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObjectCollection<SPService>)(object)Farm.Services).GetValue<SPWebService>("")).Instances).Count, formTemplate.FormId, formTemplate.OriginalFileName, solution.Name, ((SPPersistedObject)solution).Id);
					solution.Retract(DateTime.Now);
				}
			}, null, null);
		}
		if ((int)solution.DeploymentState == 0)
		{
			((SPPersistedObject)formTemplate).Farm.Solutions.Remove(solution.Name, 0u);
			SPPersistedObject val = Farm.GetObject(((SPPersistedObject)formTemplate).Id);
			if (val != (SPPersistedObject)null)
			{
				val.Delete();
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", formTemplate.OriginalFileName);
		dictionary.Add("SolutionName", solution.Name);
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.FormTemplate.Uninstall", formTemplate.FormId, dictionary2);
	}

	private void TryMarkingBroken(FormTemplate formTemplate)
	{
		FormTemplate liveFormTemplate = ((((SPPersistedObject)formTemplate).Id == Guid.Empty) ? null : Item(((SPPersistedObject)formTemplate).Id));
		if ((SPPersistedObject)(object)liveFormTemplate != (SPPersistedObject)null)
		{
			ULS.SendWatsonOnExceptionTag(1832006707u, ULSCat.msoulscat_formservices_deployment, "TryMarkingBroken failed with unhandled exception", fRethrowException: false, delegate
			{
				liveFormTemplate.CurrentState = FormTemplate.InternalStates.Broken;
				((SPPersistedObject)liveFormTemplate).Update();
			}, null, null);
		}
		if ((SPPersistedObject)(object)liveFormTemplate != (SPPersistedObject)(object)formTemplate)
		{
			formTemplate.CurrentState = FormTemplate.InternalStates.Broken;
		}
	}

	private void ValidateOmArgument(FormTemplate formTemplate)
	{
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("formTemplate");
		}
		FormTemplate formTemplate2 = null;
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if (((SPPersistedObject)item).Id == ((SPPersistedObject)formTemplate).Id)
			{
				formTemplate2 = item;
				break;
			}
		}
		if ((SPPersistedObject)(object)formTemplate2 == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorItemNotFound);
		}
	}

	private static string CreateWsp(SPFarm farm, string sourceName, string targetFolder, out string physicalSolutionName, out Guid finalFeatureId)
	{
		return CreateWspInternal(farm, sourceName, targetFolder, null, UpgradeType.Overwrite, out physicalSolutionName, out finalFeatureId);
	}

	private static string CreateUpgradeWsp(SPFarm farm, string sourceName, FormTemplate existingTemplate, UpgradeType upgradeType, string targetFolder, out string physicalSolutionName)
	{
		Guid finalFeatureId;
		return CreateWspInternal(farm, sourceName, targetFolder, existingTemplate, upgradeType, out physicalSolutionName, out finalFeatureId);
	}

	private static string CreateWspInternal(SPFarm farm, string sourceName, string targetFolder, FormTemplate existingFormTemplate, UpgradeType upgradeType, out string physicalSolutionName, out Guid finalFeatureId)
	{
		List<string> list = new List<string>();
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourceName);
		fileNameWithoutExtension = ((fileNameWithoutExtension.Length <= 16) ? ("Form-" + fileNameWithoutExtension) : ("Form-" + fileNameWithoutExtension.Substring(0, 16)));
		if (!FilePathUtils.TryVerifySolutionFileName(fileNameWithoutExtension, allowUnicode: false, requireXsnExtension: false))
		{
			fileNameWithoutExtension = string.Empty;
		}
		using (FeatureGenerator featureGenerator = new FeatureGenerator())
		{
			if ((SPPersistedObject)(object)existingFormTemplate == (SPPersistedObject)null)
			{
				featureGenerator.GenerateFeature(sourceName, targetFolder);
			}
			else
			{
				featureGenerator.GenerateUpgradeFeature(sourceName, targetFolder, existingFormTemplate, upgradeType);
			}
			finalFeatureId = featureGenerator.FeatureId;
			list.Add(featureGenerator.FeatureName);
			if (string.IsNullOrEmpty(fileNameWithoutExtension))
			{
				fileNameWithoutExtension = featureGenerator.FeatureId.ToString();
			}
			physicalSolutionName = FeatureGenerator.SolutionPhysicalName;
		}
		string path = GenerateUniqueSolutionFileName(farm, fileNameWithoutExtension);
		string text = Path.Combine(targetFolder, path);
		Guid packageID;
		if ((SPPersistedObject)(object)existingFormTemplate == (SPPersistedObject)null)
		{
			packageID = Guid.NewGuid();
		}
		else
		{
			packageID = existingFormTemplate.SolutionId;
			if (packageID.Equals(Guid.Empty))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUpgradeSolutionIdNull);
			}
		}
		FeatureGenerator.GenerateWssSolutionPackage(targetFolder, list, text, packageID);
		return text;
	}

	private static string GenerateUniqueSolutionFileName(SPFarm farm, string wspNamePrefix)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormsServerCantFindFarm);
		}
		SPSolutionCollection solutions = farm.Solutions;
		string text = wspNamePrefix + ".wsp";
		foreach (SPSolution item in (SPPersistedObjectCollection<SPSolution>)(object)solutions)
		{
			dictionary.Add(item.Name, item.Name);
		}
		if (dictionary.ContainsKey(text))
		{
			Random random = new Random();
			int num = random.Next(1000);
			do
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}.wsp", new object[2] { wspNamePrefix, num });
				num += random.Next(10);
			}
			while (dictionary.ContainsKey(text));
		}
		return text;
	}

	public static void RegisterFormTemplate(string fileFullName, SPFeatureDefinition featureDefinition)
	{
		RegisterFormTemplate(fileFullName, featureDefinition, createFormContentTypeTemplate: false);
	}

	public static void RegisterFormTemplate(string fileFullName, SPFeatureDefinition featureDefinition, bool createFormContentTypeTemplate)
	{
		RegisterFormTemplate(fileFullName, "FormServerTemplates", featureDefinition, createFormContentTypeTemplate);
	}

	public static void RegisterFormTemplate(string fileFullName, string formFolderPath, SPFeatureDefinition featureDefinition, bool createFormContentTypeTemplate)
	{
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionRegisterFormTemplate);
		if ((SPPersistedObject)(object)featureDefinition == (SPPersistedObject)null)
		{
			throw OMExceptionManager.CreateOMArgumentException("featureDefinition");
		}
		if (!((SPPersistedObject)featureDefinition).Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		ULS.SendTraceTag(1832006708u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplateCollection.RegisterFormTemplate path:{0}, featureId={1}, CTT={2}", fileFullName, ((SPPersistedObject)(object)featureDefinition != (SPPersistedObject)null) ? featureDefinition.Id.ToString() : "NULL", createFormContentTypeTemplate.ToString(CultureInfo.InvariantCulture));
		try
		{
			FilePathUtils.VerifySolutionFileName(fileFullName);
			FormsService formsService = FormsService.TryGetLocal();
			FormTemplate formTemplate = null;
			if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
			{
				formTemplate = formsService.FormTemplates.ItemFromFile(fileFullName);
			}
			ULS.SendTraceTag(1832006709u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "FormTemplateCollection.RegisterFormTemplate: found form template {0}, internallyDeployed {1}.", ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null) ? "NULL" : formTemplate.FormId.ToString(), ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null) ? "NULL" : (formTemplate.InternallyDeployed ? "true" : "false"));
			string text = null;
			if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null && formTemplate.InternallyDeployed)
			{
				Guid id = ((SPPersistedObject)formTemplate).Id;
				bool flag = false;
				try
				{
					formTemplate.UpdateFeatureInformation(featureDefinition);
				}
				catch (SPUpdatedConcurrencyException)
				{
					ULS.SendTraceTag(1832006710u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "FormTemplateCollection.RegisterFormTemplate: ignore first SPUpdatedConcurrencyException for form template {0}", ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null) ? "NULL" : formTemplate.FormId.ToString());
					flag = true;
				}
				if (flag)
				{
					formTemplate = formsService.FormTemplates.Item(id);
					formTemplate.UpdateFeatureInformation(featureDefinition);
				}
				text = formTemplate.FormId;
			}
			else
			{
				FormTemplate formTemplate2 = FormTemplate.CreateRegistered((SPPersistedObject)(object)((SPPersistedObject)featureDefinition).Farm, fileFullName, formFolderPath, featureDefinition, createFormContentTypeTemplate);
				if ((SPPersistedObject)(object)formTemplate2 != (SPPersistedObject)null)
				{
					text = formTemplate2.FormId;
				}
			}
			if (text != null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("OriginalFileName", Path.GetFileName(fileFullName));
				dictionary.Add("FeatureId", ((SPPersistedObject)(object)featureDefinition != (SPPersistedObject)null) ? Convert.ToString(featureDefinition.Id) : "null");
				dictionary.Add("Scope", ((SPPersistedObject)(object)featureDefinition != (SPPersistedObject)null) ? Convert.ToString(featureDefinition.Scope) : "null");
				Dictionary<string, string> dictionary2 = dictionary;
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.FormTemplate.Install", text, dictionary2);
			}
		}
		catch (ConverterException)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorUnsupportedXsn);
		}
	}

	public void UnregisterFormTemplate(string fileFullName, SPFeatureDefinition featureDefinition)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionUnregisterFormTemplate);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if ((SPPersistedObject)(object)featureDefinition == (SPPersistedObject)null)
		{
			throw OMExceptionManager.CreateOMArgumentException("featureDefinition");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1832006711u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Unregister XSN {0}, from FeatureId:{1}, scope: {2} .", Path.GetFileName(fileFullName), featureDefinition.Id.ToString(), ((object)featureDefinition.Scope).ToString());
		}
		SolutionInformation solutionInformation = FormTemplate.GetSolutionInformation(fileFullName);
		FormTemplate formTemplate = ItemByFormId(solutionInformation.Name);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1832006712u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Path:{0}, FeatureId:{1}:Could not find solution for feature", fileFullName, featureDefinition.Id.ToString());
			return;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1832006713u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "UnregisterFormTemplate deleting FormTemplate - FormId:{0} ({1}) Id:{2}, version:{3}, feature: {4}", formTemplate.FormId, formTemplate.OriginalFileName, ((SPPersistedObject)formTemplate).Id, ((SPPersistedObject)formTemplate).Version, featureDefinition.Name);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("OriginalFileName", Path.GetFileName(fileFullName));
		dictionary.Add("FeatureId", Convert.ToString(featureDefinition.Id));
		dictionary.Add("Scope", Convert.ToString(featureDefinition.Scope));
		Dictionary<string, string> dictionary2 = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Feature.FormTemplate.Uninstall", formTemplate.FormId, dictionary2);
		try
		{
			((SPPersistedObject)formTemplate).Delete();
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1832006753u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "UnregisterFormTemplate FormTemplate object is already deleted. FormId:{0} (SPPersistedObjectId={1}, SPPersistedObjectVersion{2}),  feature: {3}", formTemplate.FormId, ((SPPersistedObject)formTemplate).Id.ToString(), ((SPPersistedObject)formTemplate).Version, featureDefinition.Name);
		}
	}

	internal IEnumerable<FormTemplate> FormsByFeature(Guid featureId)
	{
		List<FormTemplate> list = new List<FormTemplate>();
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if (item.FeatureId == featureId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal void PrepareUndeploy(FormTemplate formTemplate)
	{
		AdminSqmHelper.Report(AdminSqmHelper.Caller.ObjectModel, AdminSqmPoints.FormTemplateCollectionRemoveFormTemplate);
		if (!Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
		}
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		ValidateOmArgument(formTemplate);
		if (!formTemplate.InternallyDeployed)
		{
			SPFeatureDefinition persistedFeatureDefinition = formTemplate.GetPersistedFeatureDefinition(formTemplate.FeatureId);
			string text = (((SPPersistedObject)(object)persistedFeatureDefinition != (SPPersistedObject)null) ? ((SPPersistedObject)persistedFeatureDefinition).DisplayName : string.Empty);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorRequiresDeployedTemplate, text);
		}
	}

	internal void ForEachTemplateVersionReadOnly(Action<FormTemplate.TemplateInformation> handler)
	{
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			if ((SPPersistedObject)(object)item == (SPPersistedObject)null)
			{
				continue;
			}
			foreach (FormTemplate.TemplateInformation value in item.SolutionVersions.Values)
			{
				if (!value.IsStaleVersion)
				{
					handler(value);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormTemplatesType));
		val.Information.SetParameter("SPDescription", (object)InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BackupRestoreUIFormTemplatesDescription));
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)this)
		{
			((IBackupRestore)item).AddBackupObjects(val);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
