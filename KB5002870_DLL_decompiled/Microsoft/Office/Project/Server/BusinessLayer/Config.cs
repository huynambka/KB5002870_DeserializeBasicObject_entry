using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Config : BusinessObject, IAdminPostConfigSetup
{
	private const string PROJECT_DRILL_DOWN_PAGE = "ProjectDrillDown.aspx";

	private const string FMT_MANAGED_LINK = "{0}/ProjectDrillDown.aspx?{1}={2}&ret=1";

	private const string PROJ_UID_PARAM = "ProjUid";

	private static string DefaultEptCreatePDPName => "ProjectInformation.aspx";

	public Config(IPlatformContext context)
		: base(context)
	{
	}

	public Config(object context)
		: base((IPlatformContext)context)
	{
	}

	public void PostProvisioningSetup(ProjectInstance projectInstance)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
		{
			_context.Error.SendTraceTag(947350132u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Starting PostProvisioningSetup as user {0}", _context.ResId);
		}
		else
		{
			_context.Error.SendTraceTag(35997026u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Starting PostProvisioningSetup as user {0} ({1}).", PIIUtility.FormatForPIIScrub(_context.UserName), _context.ResId);
		}
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		using ProvisioningOperationState provisioningOperationState = new ProvisioningOperationState(projectInstance, ProjectProvisionResultsType.Failed);
		try
		{
			bool flag = !((SPPersistedUpgradableObject)_context.Site.ContentDatabase).NeedsUpgrade || (int)((SPPersistedUpgradableObject)_context.Site.ContentDatabase).IsBackwardsCompatible == 1;
			_context.Error.SendTraceTag(1718053168u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "IsContentDatabaseUpgraded={0}.", flag);
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.LCID);
			if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo))
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			projectInstance.ProvisioningResult &= ~ProjectProvisionResultsType.PostProvisioningStepIsIncomplete;
			if (flag)
			{
				PostProvisioningMethodExecutor(PrepWssTemplate, "PrepWssTemplate");
				PostProvisioningMethodExecutor(InitializePermissionMode, "Security Mode");
			}
			PostProvisioningMethodExecutor(CreateBuiltInLookupTableAndCustomFields, "CreateBuiltInLookupTableAndCustomFields");
			PostProvisioningMethodExecutor(NotifyRDSAboutBuiltInResources, "NotifyRDSAboutBuiltInResources");
			PostProvisioningMethodExecutor(new TimeSheet(_context).UpdateCurrentTimesheetViewSet, "UpdateCurrentTimesheetViewSet");
			PostProvisioningMethodExecutor(ConfigureAndBackupEGlobalCalendar, "ConfigureAndBackupEGlobalCalendar");
			if (flag)
			{
				PostProvisioningMethodExecutor(ActivatePWAWorkflowFeature, "ActivatePWAWorkflowFeature", webIdCheck: true);
				PostProvisioningMethodExecutor(NotifyRDSAboutBuiltInWorkflowMetadata, "NotifyRDSAboutBuiltInWorkflowMetadata");
				PostProvisioningMethodExecutor(CheckDatabaseForPDPLinks, "CheckDatabaseForPDPLinks", webIdCheck: true);
				PostProvisioningMethodExecutor(ActivatePWAWebThemesFeature, "ActivatePWAWebThemesFeature", webIdCheck: true);
				PostProvisioningMethodExecutor(ActivateResourceEngagements, "Activate ResourceEngagements", webIdCheck: true);
				PostProvisioningMethodExecutor(SetupReportCenterFromProvisioning, "SetupReportCenterFromProvisioning", webIdCheck: true);
				PostProvisioningMethodExecutor(UpdateProjectSiteProjectDetailsLinks, "UpdateProjectSiteProjectDetailsLinks", webIdCheck: true);
			}
			else
			{
				ULS.SendTraceTag(2143176u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Provisioning steps requiring an upgraded content database have been skipped because the content database '{0}' is not upgraded.", ((SPPersistedObject)_context.Site.ContentDatabase).DisplayName);
				projectInstance.ProvisioningResult |= ProjectProvisionResultsType.PostProvisioningStepIsIncomplete;
			}
			if (_context.Error.HasErrors)
			{
				ULSEvent.eventULS7381.Send(_context.Site.Url, _context.Error.GetAllErrorsXml().OuterXml);
				string text = string.Format(CultureInfo.InvariantCulture, "PostProvisioningSetup completed with errors: {0};", new object[1] { _context.Error.GetAllErrorsXml().OuterXml });
				_context.Error.SendTraceTag(947350134u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, text);
				throw new ProvisionException(text);
			}
			ULSEvent.eventULS7382.Send(_context.Site.Url);
			if (projectInstance.ProvisioningResult.HasWarnings())
			{
				_context.Error.SendTraceTag(2487391u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PostProvisioningSetup finished with warnings.");
			}
			else
			{
				_context.Error.SendTraceTag(947350133u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PostProvisioningSetup finished successfully.");
			}
			provisioningOperationState.RecordSuccess();
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS7381.Send(_context.Site.Url, ex.Message);
			throw;
		}
		finally
		{
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	public void PostProvisioningMethodExecutor(Action method, string methodDescription, bool webIdCheck = false)
	{
		try
		{
			if (webIdCheck && _context.PWAWebId == Guid.Empty)
			{
				_context.Error.SendTraceTag(18212548u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Skipping {0}, PWA WebId is Guid.Empty, topSiteUrl: {1}.", methodDescription, _context.Site.Url);
				return;
			}
			_context.Error.SendTraceTag(18212549u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "{0} initialization...", methodDescription);
			method();
			_context.Error.SendTraceTag(18212550u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "{0} completed for Site: {1}, SiteID: {2}", methodDescription, _context.Site.Url, _context.Site.ID);
		}
		catch (UnauthorizedAccessException ex)
		{
			_context.Error.SendTraceTag(18212551u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Access denied: Skipping {0} for PWA WebId: {1}, topSiteUrl: {2}, exception: {3}", methodDescription, _context.PWAWebId, _context.Site.Url, ex);
		}
		catch (Exception ex2)
		{
			_context.Error.SendExceptionTag(18212552u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex2, "{0} failed for Site: {1}", methodDescription, _context.Site.Url);
			throw new ProvisionException(methodDescription + " failed ", ex2);
		}
	}

	public void DeployReportCenterContentForLanguagePack(int lcid)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
		try
		{
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb web)
			{
				if (web.Features[ReportingConstants.PWABIDocLibsFeatureId] != null)
				{
					LanguagePackReportsUploader languagePackReportsUploader = new LanguagePackReportsUploader(web, new CultureInfo[1]
					{
						new CultureInfo(lcid)
					});
					languagePackReportsUploader.UploadContent();
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ProjectInstance projectInstance = _context.GetProjectInstance();
		CultureInfo reportCenterCulture = new CultureInfo(projectInstance.Lcid);
		CultureInfo item = new CultureInfo(lcid);
		using ProjectServerReportCenter projectServerReportCenter = new ProjectServerReportCenter(_context);
		projectServerReportCenter.OpenReportCenter();
		if (!projectServerReportCenter.CheckIfReportCenterContentExistsForLanguage(lcid))
		{
			_context.Error.SendTraceTag(2417694u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Language {0} skipped when running SetupReportCenter('Lang Pack Provisioning') method: Language pack was not installed", new object[1] { lcid }));
		}
		else
		{
			UpdateContentForLanguages(projectServerReportCenter, reportCenterCulture, new List<CultureInfo> { item });
		}
	}

	private void CreateBuiltInLookupTableAndCustomFields()
	{
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.DefaultLCID);
		ULSEvent.eventULS7384.Send();
		LookupTableConfig.CreateLookupTables(_context, false, new RBSLookupTable(cultureInfo), new CostTypeLookupTable(cultureInfo), new HealthLookupTable(cultureInfo), new ProjectImpactLookupTable(cultureInfo), new RelativeImportanceLookupTable(cultureInfo), new ProjectDepartmentsLookupTable(cultureInfo));
		ULSEvent.eventULS7385.Send();
		CustomFields customFields = new CustomFields(_context);
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		CustomFieldDataSet existingCustomFields = customFields.ReadCustomFields(string.Empty, autoCheckOut: false);
		CreateCustomFieldRows(customFieldDataSet, existingCustomFields, cultureInfo);
		if (customFieldDataSet.CustomFields.Count > 0)
		{
			ULSEvent.eventULS7386.Send();
			customFields.CreateCustomFields(customFieldDataSet, validateOnly: false, autoCheckIn: true);
			ULSEvent.eventULS7387.Send();
		}
	}

	private void CreateCustomFieldRows(CustomFieldDataSet builtInCfs, CustomFieldDataSet existingCustomFields, CultureInfo defaultCI)
	{
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.RBS_MD_PROP_UID))
		{
			CreateRbsCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.TEAM_MD_PROP_UID))
		{
			CreateTeamNameCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.COST_TYPE_MD_PROP_UID))
		{
			CreateCostTypeCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.TASK_HEALTH_MD_PROP_UID))
		{
			CreateTaskHealthCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.PROJECT_IMPACT_MD_PROP_UID))
		{
			CreateProjectImpactCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
		{
			CreateRelativeImportanceCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.PROJECT_DEPARTMENT_MD_PROP_UID))
		{
			CreateProjectDepartmentCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
		{
			CreateResourceDepartmentCustomField(builtInCfs, defaultCI);
		}
		if (!CustomFieldAlreadyExists(existingCustomFields, CustomField.TASK_FLAG_STATUS_MD_PROP_UID))
		{
			CreateTaskFlagStatusCustomField(builtInCfs, defaultCI);
		}
	}

	private static bool CustomFieldAlreadyExists(CustomFieldDataSet existingCustomFields, Guid mdPropUid)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = existingCustomFields.CustomFields.FindByMD_PROP_UID(mdPropUid);
		return customFieldsRow != null;
	}

	private static void CreateRbsCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.RBS_MD_PROP_UID;
		customFieldsRow.MD_PROP_ID = CustomField.RBS_MD_PROP_ID;
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.RBS_MD_PROP_UID_SECONDARY;
		customFieldsRow.MD_PROP_ID_SECONDARY = CustomField.RBS_MD_PROP_ID_SECONDARY;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_RBS_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.RBS_LT_UID;
		customFieldsRow.MD_PROP_ROLLDOWN_TO_ASSN = true;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateTeamNameCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.TEAM_MD_PROP_UID;
		customFieldsRow.MD_PROP_ID = CustomField.TEAM_MD_PROP_ID;
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.TEAM_MD_PROP_UID_SECONDARY;
		customFieldsRow.MD_PROP_ID_SECONDARY = CustomField.TEAM_MD_PROP_ID_SECONDARY;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_TEAMNAME_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_ROLLDOWN_TO_ASSN = true;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateCostTypeCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.COST_TYPE_MD_PROP_UID;
		customFieldsRow.MD_PROP_ID = CustomField.COST_TYPE_MD_PROP_ID;
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.COST_TYPE_MD_PROP_UID_SECONDARY;
		customFieldsRow.MD_PROP_ID_SECONDARY = CustomField.COST_TYPE_MD_PROP_ID_SECONDARY;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_COSTTYPE_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.COST_TYPE_LT_UID;
		customFieldsRow.MD_PROP_ROLLDOWN_TO_ASSN = true;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateTaskHealthCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.TASK_HEALTH_MD_PROP_UID;
		customFieldsRow.MD_PROP_ID = CustomField.TASK_HEALTH_MD_PROP_ID;
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.TASK_HEALTH_MD_PROP_UID_SECONDARY;
		customFieldsRow.MD_PROP_ID_SECONDARY = CustomField.TASK_HEALTH_MD_PROP_ID_SECONDARY;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_HEALTH_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.TASK_HEALTH_LT_UID;
		customFieldsRow.MD_PROP_DEFAULT_VALUE = LookupTables.TASK_HEALTH_BLANK_LT_STRUCT_UID;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateProjectImpactCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.PROJECT_IMPACT_MD_PROP_UID;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_IMPACT_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID;
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.PROJECT_IMPACT_LT_UID;
		customFieldsRow.MD_PROP_DEFAULT_VALUE = LookupTables.PROJECT_IMPACT_NONE_LT_STRUCT_UID;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateRelativeImportanceCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_RELATIVE_IMPORTANCE_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = Microsoft.Office.Project.Server.Library.Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID;
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.RELATIVE_IMPORTANCE_LT_UID;
		customFieldsRow.MD_PROP_DEFAULT_VALUE = LookupTables.RELATIVE_IMPORTANCE_EQUAL_LT_STRUCT_UID;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateProjectDepartmentCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.PROJECT_DEPARTMENT_MD_PROP_UID;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_PROJECT_DEPARTMENTS_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.DEPARTMENTS_LT_UID;
		customFieldsRow.MD_PROP_IS_LEAF_NODE_ONLY = false;
		customFieldsRow.MD_PROP_IS_EDITABLE_IN_VISIBILITY = true;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateResourceDepartmentCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID;
		customFieldsRow.MD_PROP_ID = 0;
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID_SECONDARY;
		customFieldsRow.MD_PROP_ID_SECONDARY = 0;
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_RESOURCE_DEPARTMENTS_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 21;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_LOOKUP_TABLE_UID = LookupTables.DEPARTMENTS_LT_UID;
		customFieldsRow.MD_PROP_IS_LEAF_NODE_ONLY = false;
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	private static void CreateTaskFlagStatusCustomField(CustomFieldDataSet builtInCfs, CultureInfo defaultCI)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = builtInCfs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = CustomField.TASK_FLAG_STATUS_MD_PROP_UID;
		customFieldsRow.SetMD_PROP_IDNull();
		customFieldsRow.MD_PROP_UID_SECONDARY = CustomField.TASK_FLAG_STATUS_MD_PROP_UID_SECONDARY;
		customFieldsRow.SetMD_PROP_ID_SECONDARYNull();
		customFieldsRow.MD_PROP_NAME = PSResourceManager.PSI.GetString("CUSTFLD_FLAG_STATUS_NAME_TXT", defaultCI);
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);
		customFieldsRow.MD_PROP_TYPE_ENUM = 17;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_PROP_ROLLDOWN_TO_ASSN = true;
		customFieldsRow.SetMD_LOOKUP_TABLE_UIDNull();
		customFieldsRow.SetMD_PROP_DEFAULT_VALUENull();
		builtInCfs.CustomFields.AddCustomFieldsRow(customFieldsRow);
	}

	public void NotifyRDSAboutBuiltInResources()
	{
		ReportingResourcesListDataSet listOfAllEnterpriseResources = _context.Dal.Operational.Resource.GetListOfAllEnterpriseResources();
		ReportingResourceUIDListDataSet enterpriseResourceUidList = _context.Dal.Reporting.ReportingResource.GetEnterpriseResourceUidList();
		for (int i = 0; i < listOfAllEnterpriseResources.ListOfResources.Count; i++)
		{
			ReportingResourcesListDataSet.ListOfResourcesRow listOfResourcesRow = listOfAllEnterpriseResources.ListOfResources[i];
			Guid resourceUID = listOfResourcesRow.ResourceUID;
			if (enterpriseResourceUidList.ListOfResourceUid.FindByResourceUID(resourceUID) == null)
			{
				QueueSystem.SendReportingResourceChanged(_context, resourceUID, ReportingResourceChangeType.All, ReportingChangeType.Add);
			}
		}
	}

	public void NotifyRDSAboutBuiltInWorkflowMetadata()
	{
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
		bool flag = false;
		for (int i = 0; i < workflowDataSet.EnterpriseProjectType.Count; i++)
		{
			if (!flag && workflowDataSet.EnterpriseProjectType[i].IS_DEFAULT_PROJECT_TYPE)
			{
				Guid eNTERPRISE_PROJECT_TYPE_UID = workflowDataSet.EnterpriseProjectType[i].ENTERPRISE_PROJECT_TYPE_UID;
				string eNTERPRISE_PROJECT_TYPE_NAME = workflowDataSet.EnterpriseProjectType[i].ENTERPRISE_PROJECT_TYPE_NAME;
				try
				{
					_context.Dal.Reporting.ReportingProject.UpdateAllProjectsWithDefaultEpt(eNTERPRISE_PROJECT_TYPE_UID, eNTERPRISE_PROJECT_TYPE_NAME);
				}
				catch (SqlException ex)
				{
					_context.Error.SendTraceTag(1680893817u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Caught SQL Exception while updating all projects with default EPT UID {0}, default EPT name {1}. Continuing with the rest of the provisioning process. Exception {2}.", eNTERPRISE_PROJECT_TYPE_UID, PIIUtility.FormatForPIIScrub(eNTERPRISE_PROJECT_TYPE_NAME), ex);
				}
				flag = true;
			}
			QueueSystem.SendReportingEptSync(workflowDataSet.EnterpriseProjectType[i].ENTERPRISE_PROJECT_TYPE_UID, EnterpriseProjectTypeSyncAction.AddOrUpdateEpt, _context, Guid.Empty);
		}
	}

	private void ActivatePWAWorkflowFeature()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				try
				{
					_context.Error.SendTraceTag(1651100u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "ActivatePWAWorkflowFeature: OpenWeb PWA WebId {0}, topSiteUrl: {1}", _context.PWAWebId, _context.Site.Url);
					SPWeb val2 = val.OpenWeb(_context.PWAWebId);
					try
					{
						if (val2 == null)
						{
							_context.Error.SendTraceTag(894353u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Activate PWAWorkflow Feature: pwa web object is null");
							return;
						}
						val2.Features.Add(Activity.PWAWORKFLOW_FEATURE_UID);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (InvalidOperationException ex)
				{
					_context.Error.SendTraceTag(894354u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Activate PWAWorkflow feature: InvalidOperation {0}.", ex);
				}
				catch (DuplicateNameException ex2)
				{
					_context.Error.SendTraceTag(894355u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Activate PWAWorkflow feature: DuplicateNameException {0}.", ex2);
				}
				catch (FileNotFoundException ex3)
				{
					_context.Error.SendTraceTag(1651101u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Activate PWAWorkflow feature: FileNotFoundException {0}.", ex3);
				}
				if (!DoesDefaultEPTExist())
				{
					PDPListItemCache instance = PDPListItemCache.GetInstance(PDPUtility.GetPDPListObject(val));
					InstallDefaultEPT(instance);
					_context.Error.SendTraceTag(2004118630u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "InstallDefaultEPT BasicProjectPlan");
				}
				try
				{
					_context.Dal.BeginTransaction();
					_context.Dal.Operational.Workflow.AssociateDefaultEnterpriseProjectType();
					_context.Dal.CommitTransaction();
				}
				catch (SqlException)
				{
					_context.Dal.RollbackTransaction();
					_context.Error.SendTraceTag(942761064u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Association of existing projects with default Enterprise Project Type failed.");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private static string GetBasicEPTProjIconUrl()
	{
		return "/$LAYOUTS/inc/pwa/images/CenterNormalProject.png";
	}

	private static string GetSpTaskListEPTProjIconUrl()
	{
		return "/$LAYOUTS/inc/pwa/images/centerspproject.png";
	}

	private bool DoesDefaultEPTExist()
	{
		DataSet dataSet = _context.Dal.Operational.Workflow.DefaultEPTCount();
		if (dataSet != null && dataSet.Tables[0] != null)
		{
			DataTable dataTable = dataSet.Tables[0];
			if (dataTable.Rows.Count == 1)
			{
				return 0 != (int)dataTable.Rows[0]["DEFAULT_EPT_COUNT"];
			}
		}
		return false;
	}

	private void InstallDefaultEPT(PDPListItemCache listItemCache)
	{
		_context.Error.SendTraceTag(942761068u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Entering InstallDefaultEPT");
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		try
		{
			WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadWorkflowEnterpriseProjectTypes(PsSharePointUtils.GetWssLayoutsFolder(_context.Site));
			_context.Error.SendTraceTag(942761069u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Provisioning the Default Enterprise Project Type.");
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType.NewEnterpriseProjectTypeRow();
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID = Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.EnterpriseProjectTypeUid;
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME = PSResourceManager.PSI.GetString("ENTERPRISE_PROJECT_TYPE_DEFAULT_EPT_NAME");
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION = PSResourceManager.PSI.GetString("ENTERPRISE_PROJECT_TYPE_DEFAULT_EPT_DESC");
			enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE = true;
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = 150;
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL = GetBasicEPTProjIconUrl();
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = "ProjectSite#0";
			enterpriseProjectTypeRow.IS_MANAGED_PROJECT = true;
			enterpriseProjectTypeRow.PROJ_IDENTIFIER_SEED = 100000;
			enterpriseProjectTypeRow.AUTO_CREATE_SUBWEBS = 2;
			enterpriseProjectTypeRow.WSS_DEFAULT_LANGUAGE = readOnlySettings.GetValue<int>("WADMIN_DEFAULT_LANGUAGE");
			enterpriseProjectTypeRow.WSTS_SERVER_UID = readOnlySettings.GetValue<Guid>("WADMIN_CURRENT_STS_SERVER_UID");
			enterpriseProjectTypeRow.WSS_SERVER_URL = readOnlySettings.GetValue<string>("WADMIN_DEFAULT_SITE_COLLECTION");
			enterpriseProjectTypeRow.SYNC_USERS_TO_PROJECT_SITE = false;
			enterpriseProjectTypeRow.SYNC_TASKS_TO_TASKLIST = false;
			WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = workflowDataSet.EnterpriseProjectType.NewEnterpriseProjectTypeRow();
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_UID = Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.VisibilityEnterpriseProjectTypeUid;
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_NAME = PSResourceManager.PSI.GetString("ENTERPRISE_PROJECT_TYPE_DEFAULT_VISIBILITY_EPT_NAME");
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_DESCRIPTION = PSResourceManager.PSI.GetString("ENTERPRISE_PROJECT_TYPE_DEFAULT_VISIBILITY_EPT_DESC");
			enterpriseProjectTypeRow2.IS_DEFAULT_PROJECT_TYPE = false;
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_ORDER = 100;
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_TYPE_IMAGE_URL = GetSpTaskListEPTProjIconUrl();
			enterpriseProjectTypeRow2.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = "ProjectSite#0";
			enterpriseProjectTypeRow2.IS_MANAGED_PROJECT = false;
			enterpriseProjectTypeRow2.PROJ_IDENTIFIER_SEED = 200000;
			enterpriseProjectTypeRow2.AUTO_CREATE_SUBWEBS = 1;
			enterpriseProjectTypeRow2.WSS_DEFAULT_LANGUAGE = readOnlySettings.GetValue<int>("WADMIN_DEFAULT_LANGUAGE");
			enterpriseProjectTypeRow2.WSTS_SERVER_UID = readOnlySettings.GetValue<Guid>("WADMIN_CURRENT_STS_SERVER_UID");
			enterpriseProjectTypeRow2.WSS_SERVER_URL = readOnlySettings.GetValue<string>("WADMIN_DEFAULT_SITE_COLLECTION");
			enterpriseProjectTypeRow2.SYNC_USERS_TO_PROJECT_SITE = false;
			enterpriseProjectTypeRow2.SYNC_TASKS_TO_TASKLIST = true;
			workflowDataSet.EnterpriseProjectType.AddEnterpriseProjectTypeRow(enterpriseProjectTypeRow);
			workflowDataSet.EnterpriseProjectType.AddEnterpriseProjectTypeRow(enterpriseProjectTypeRow2);
			SPListItem pdpListItem = listItemCache.SPListItemFromPDPUrl(DefaultEptCreatePDPName);
			SPListItem pdpListItem2 = listItemCache.SPListItemFromPDPUrl("Schedule.aspx");
			SPListItem pdpListItem3 = listItemCache.SPListItemFromPDPUrl("ProjectDetails.aspx");
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.EnterpriseProjectTypeUid, pdpListItem, 0, isCreatePdp: true);
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.EnterpriseProjectTypeUid, pdpListItem2, 0, isCreatePdp: false);
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.EnterpriseProjectTypeUid, pdpListItem3, 1, isCreatePdp: false);
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.VisibilityEnterpriseProjectTypeUid, pdpListItem3, 0, isCreatePdp: true);
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.VisibilityEnterpriseProjectTypeUid, pdpListItem3, 0, isCreatePdp: false);
			AddProjectDetailPageToEPT(workflowDataSet.EnterpriseProjectTypePDPs, Microsoft.Office.Project.Server.Library.Workflow.BasicProjectPlanEnterpriseProjectType.VisibilityEnterpriseProjectTypeUid, pdpListItem2, 1, isCreatePdp: false);
			Workflow workflow = new Workflow(_context);
			workflow.UpdateEnterpriseProjectType(workflowDataSet, useTransaction: true);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(942761070u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, "Cannot install default Enterprise Project Type. Error was {0}", ex);
			throw;
		}
		finally
		{
			_context.Error.SendTraceTag(942761071u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving InstallDefaultEPT");
		}
	}

	private void AddProjectDetailPageToEPT(WorkflowDataSet.EnterpriseProjectTypePDPsDataTable eptPDPsDataTable, Guid eptUniqueId, SPListItem pdpListItem, int pdpPosition, bool isCreatePdp)
	{
		if (pdpListItem == null)
		{
			_context.Error.SendTraceTag(1664184949u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Monitorable, string.Format(CultureInfo.InvariantCulture, "Error configuring EPT {0}, unable to find PDP (position: {1}, is create: {2})", new object[3] { eptUniqueId, pdpPosition, isCreatePdp }));
			throw new ArgumentException("pdpListItem");
		}
		WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow = eptPDPsDataTable.FindByENTERPRISE_PROJECT_TYPE_UIDPDP_UIDIS_CREATE_PDP(eptUniqueId, pdpListItem.UniqueId, isCreatePdp);
		if (enterpriseProjectTypePDPsRow == null)
		{
			if (isCreatePdp)
			{
				ClearExistingCreatePdp(eptPDPsDataTable, eptUniqueId);
			}
			enterpriseProjectTypePDPsRow = eptPDPsDataTable.NewEnterpriseProjectTypePDPsRow();
			enterpriseProjectTypePDPsRow.ENTERPRISE_PROJECT_TYPE_UID = eptUniqueId;
			enterpriseProjectTypePDPsRow.PDP_UID = pdpListItem.UniqueId;
			enterpriseProjectTypePDPsRow.PDP_ID = ((SPItem)pdpListItem).ID;
			enterpriseProjectTypePDPsRow.PDP_POSITION = pdpPosition;
			enterpriseProjectTypePDPsRow.PDP_NAME = PDPSharePointItem.GetDisplayName(pdpListItem);
			enterpriseProjectTypePDPsRow.IS_CREATE_PDP = isCreatePdp;
			eptPDPsDataTable.AddEnterpriseProjectTypePDPsRow(enterpriseProjectTypePDPsRow);
		}
	}

	private void ClearExistingCreatePdp(WorkflowDataSet.EnterpriseProjectTypePDPsDataTable eptPDPsDataTable, Guid eptUniqueId)
	{
		IEnumerable<WorkflowDataSet.EnterpriseProjectTypePDPsRow> collection = from row in eptPDPsDataTable.Rows.OfType<WorkflowDataSet.EnterpriseProjectTypePDPsRow>()
			where row.IS_CREATE_PDP && row.ENTERPRISE_PROJECT_TYPE_UID == eptUniqueId
			select row;
		List<WorkflowDataSet.EnterpriseProjectTypePDPsRow> list = new List<WorkflowDataSet.EnterpriseProjectTypePDPsRow>(collection);
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow item in list)
		{
			_context.Error.SendTraceTag(1630613614u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, string.Concat(item.PDP_NAME, " was previously assigned as the create PDP for the EPT ", eptUniqueId, ". It has been removed."));
			item.Delete();
		}
	}

	public void PrepWssTemplate()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		_context.Error.SendTraceTag(947350138u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PrepWssTemplate: START configuring OOB PWA app root roles and web templates.");
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (val2 == null)
					{
						_context.Error.SendTraceTag(947350320u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PrepWssTemplate: web object is null");
					}
					else
					{
						string wADMIN_DEFAULT_SITE_COLLECTION = val2.ServerRelativeUrl.Trim('/');
						int lCID = _context.ContextInfo.LanguageCulture.LCID;
						if (!SharePointWrapper.TemplateLCIDExists(val2, lCID))
						{
							_context.Error.SendEventTag(947350322u, ULSCat.msoulscat_PS_ProjectServerProvisioning, PSUlsEventID.WSSWrongWebTemplateLCIDEvent, val2.Url, lCID);
						}
						WssSettingsDataSet wssSettingsDataSet = new Admin(_context).ReadWssSettings();
						WssSettingsDataSet wssSettingsDataSet2 = new WssSettingsDataSet();
						wssSettingsDataSet2.WssAdmin.ImportRow(wssSettingsDataSet.WssAdmin[0]);
						WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet2.WssAdmin[0];
						wssAdminRow.WADMIN_CURRENT_STS_SERVER_UID = _context.Site.ID;
						wssAdminRow.WADMIN_DEFAULT_SITE_COLLECTION = wADMIN_DEFAULT_SITE_COLLECTION;
						wssAdminRow.WADMIN_STS_TEMPLATE_LCID = lCID;
						wssAdminRow.WADMIN_STS_TEMPLATE_ID = "ProjectSite#0";
						wssSettingsDataSet.WssAdmin.Merge(wssSettingsDataSet2.WssAdmin);
						_context.Dal.Operational.Admin.UpdateWSSSettingsDataSetToDatabase(wssSettingsDataSet);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		_context.Error.SendTraceTag(947350323u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PrepWssTemplate: DONE configuring OOB PWA app root roles and web templates.");
	}

	private void UpdateContentForLanguages(ProjectServerReportCenter psReportingCenter, CultureInfo reportCenterCulture, List<CultureInfo> contentLanguages)
	{
		foreach (CultureInfo contentLanguage in contentLanguages)
		{
			if (contentLanguage.LCID != reportCenterCulture.LCID)
			{
				psReportingCenter.UpdateReportCenterTitle(contentLanguage);
			}
		}
		string text = string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { string.Join("', '", contentLanguages.Select((CultureInfo culture) => culture.Name).ToArray()) });
		try
		{
			_context.Error.SendTraceTag(930442105u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Deploying Report Center RDB content for {0} language(s)", new object[1] { text }));
			psReportingCenter.DeployAllODataContent(contentLanguages.ToArray());
			if (BILegacyFeatureActivatedOnBIWeb())
			{
				psReportingCenter.DeployAllLegacyContent(contentLanguages.ToArray());
			}
			else
			{
				ActivatePWABILegacyContentFeature();
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendEventTag(846620260u, ULSCat.msoulscat_PS_ServerBI, PSUlsEventID.EURReportCenterContentDeploymentFailed, ex.Message);
			throw;
		}
	}

	public void ActivatePWABILegacyContentFeature()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
		try
		{
			SPWeb val2 = val.OpenWeb(_context.PWAWebId);
			try
			{
				if (val2 == null)
				{
					_context.Error.SendTraceTag(1709706u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent Feature: pwa web object is null");
					return;
				}
				if (val2.IsRootWeb)
				{
					SPWeb val3 = val.OpenWeb("ProjectBICenter");
					try
					{
						if (val3 == null)
						{
							_context.Error.SendTraceTag(1709707u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent Feature: BI web object is null");
						}
						else
						{
							val3.Features.Add(Activity.PWABICENTER_FEATURE_UID);
						}
						return;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				SPWeb val4 = val.OpenWeb(val2.ServerRelativeUrl + "/ProjectBICenter");
				try
				{
					if (val4 == null)
					{
						_context.Error.SendTraceTag(1709708u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Activate PWABILegacyContent Feature: BI web object is null");
					}
					else
					{
						val4.Features.Add(Activity.PWABICENTER_FEATURE_UID);
					}
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (InvalidOperationException ex)
		{
			_context.Error.SendTraceTag(1709709u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent feature: InvalidOperation {0}.", ex);
		}
		catch (DuplicateNameException ex2)
		{
			_context.Error.SendTraceTag(1709710u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent feature: DuplicateNameException {0}.", ex2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool BILegacyFeatureActivatedOnBIWeb()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
		try
		{
			SPWeb val2 = val.OpenWeb(_context.PWAWebId);
			try
			{
				if (val2 == null)
				{
					_context.Error.SendTraceTag(2417695u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent Feature: pwa web object is null");
					return false;
				}
				string text = (val2.IsRootWeb ? "ProjectBICenter" : (val2.ServerRelativeUrl + "/ProjectBICenter"));
				SPWeb val3 = val.OpenWeb(text);
				try
				{
					if (val3 == null)
					{
						_context.Error.SendTraceTag(2417696u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "Activate PWABILegacyContent Feature: BI web object is null");
						return false;
					}
					IEnumerable<SPFeature> source = ((IEnumerable<SPFeature>)val3.Features).Where((SPFeature sp) => sp.DefinitionId.CompareTo(Activity.PWABICENTER_FEATURE_UID) == 0);
					return source.Count() != 0;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ConfigureAndBackupEGlobalCalendar()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_context.Dal.Versions.Admin.ValidateGlobalProjectArchive())
			{
				_context.Error.SendTraceTag(1667732u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Verbose, "Found valid archived EGlobal Calendar. No configuration needed.");
				return;
			}
			_context.Error.SendTraceTag(1667733u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.Verbose, "EGlobal Calendar backup not found. Performing EGlobal Calendar configuration and backup.");
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1667734u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.High, "Failed to validate EGlobal Calendar: {0}", ex);
			throw;
		}
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.DefaultLCID);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		string text = PSResourceManager.PSI.GetString("BASE_CAL_WEEKDAYMAP", cultureInfo);
		string text2 = PSResourceManager.PSI.GetString("BASE_CAL_DEFAULTWORKINGDAYSHIFTS", cultureInfo);
		DayInfo val = WebProjDataReader.ReadDayInfo(text2);
		RelTime workTime = val.GetWorkTime(RelTime.EndOfDay, true);
		num3 = ((RelTime)(ref workTime)).Minutes;
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		DateTime defStartTime = todaysDate.AddMinutes(val.GetDayStart());
		DateTime defFinishTime = todaysDate.AddMinutes(val.GetDayEnd());
		string[] array = LoadLocCalStrings(cultureInfo);
		DayInfo[] array2 = (DayInfo[])(object)new DayInfo[7];
		char[] array3 = text.ToCharArray();
		for (int i = 0; i < 7; i++)
		{
			if (array3[i] == '1')
			{
				array2[i] = (string.IsNullOrEmpty(array[i]) ? val.Clone() : WebProjDataReader.ReadDayInfo(array[i]));
				num += 4;
				int num4 = num2;
				RelTime workTime2 = array2[i].GetWorkTime(RelTime.EndOfDay, true);
				num2 = num4 + ((RelTime)(ref workTime2)).Minutes;
			}
			else
			{
				array2[i] = new DayInfo();
			}
		}
		StandardWeekWorkDefinition val2 = new StandardWeekWorkDefinition("", DayType.MinValue, DayType.MaxValue, array2);
		ByteArray val3 = WebProjDataReader.CreateStandardWeek((WorkDefinition)(object)val2);
		try
		{
			_context.Dal.Operational.Admin.UpdateEglobalCalendar(val3.Data, defStartTime, defFinishTime, num3, num2, num);
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(1731423284u, ULSCat.msoulscat_PS_ProjectArchiveRestore, ULSTraceLevel.High, "Failed to update EGlobal Calendar: {0}", ex2);
			throw;
		}
		_context.Error.SendTraceTag(1718053940u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Backup EGlobal Calendar enqueuing ...");
		Admin admin = new Admin(_context);
		admin.QueueArchiveGlobalProject(PSUtility.NewSequentialUid());
		_context.Error.SendTraceTag(1718053941u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Backup EGlobal Calendar queued.");
	}

	private string[] LoadLocCalStrings(CultureInfo defaultCI)
	{
		return new string[7]
		{
			PSResourceManager.PSI.GetString("BASE_CAL_SUNDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_MONDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_TUESDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_WEDNESDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_THURSDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_FRIDAYSHIFTS", defaultCI),
			PSResourceManager.PSI.GetString("BASE_CAL_SATURDAYSHIFTS", defaultCI)
		};
	}

	private void CheckDatabaseForPDPLinks()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(_context.Site.ID, _context.UrlZone);
			if (!WorkflowDatabaseSyncCheck.CheckSharePointReferences(context))
			{
				_context.Error.AddGeneralErrorTag(1731293039u, ULSCat.msoulscat_PS_ProjectServerProvisioning, null, PSErrorID.ProjectDetailPagesMissingPDPLinks);
			}
		});
	}

	private void InitializePermissionMode()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		using (IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(_context.Site.ID, _context.UrlZone))
		{
			new Security(context).InitializePermissionModeInPostProvisioning();
		}
		_context.ResetRequestState();
	}

	private void ActivatePWAWebThemesFeature()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		Guid guid = new Guid("A3A641F4-1A31-4110-B6D2-6A443371B89B");
		SPSite val = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
		try
		{
			SPWeb val2 = val.OpenWeb(_context.PWAWebId);
			try
			{
				if (val2.Features[guid] == null)
				{
					ULS.SendTraceTag(2396831u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature PWAWebThemesFeatureId with ID={0}", guid);
					val2.Features.Add(guid);
				}
				else
				{
					ULS.SendTraceTag(2396832u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "PWAWebThemesFeatureId feature already actiavated with ID={0}", guid);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ActivateResourceEngagements()
	{
		_context.Error.SendTraceTag(38596755u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Activating Resource Engagements feature");
		_context.Dal.Operational.Admin.EnableResourceEngagements();
	}

	private void SetupReportCenterFromProvisioning()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		bool biFeatureEnabled = false;
		_context.Error.SendTraceTag(1718053175u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Enabling BI feature from provisioning.");
		SPSite val = new SPSite(_context.Site.ID, _context.Site.Zone, SPUserToken.SystemAccount);
		try
		{
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb web)
			{
				biFeatureEnabled = Utils.TryActivateNewBIFeatures(web);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!biFeatureEnabled)
		{
			_context.Error.SendTraceTag(16856704u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "SetupReportCenterFromProvisioning failed.");
			throw new ProvisionException("Enabling BI feature failed.");
		}
	}

	private void UpdateProjectSiteProjectDetailsLinks()
	{
		foreach (SPWeb item in _context.Site.SafeEnumerateWebs())
		{
			try
			{
				if (item.Features[WSS.PWSManagedFeatureUid] != null || item.Features[WSS.PWSVisibilityFeatureUid] != null)
				{
					RefreshQuickLaunchLink(item);
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				_context.Error.SendTraceTag(2450241u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Access denied: Skipping UpdateProjectSiteProjectDetailsLinks for the web: PWA WebId: {0}, topSiteUrl: {1}, exception: {2}", item.ID, _context.Site.Url, ex);
			}
		}
	}

	private void RefreshQuickLaunchLink(SPWeb web)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		string text = string.Empty;
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
		try
		{
			SPWeb val2 = val.OpenWeb(_context.PWAWebId);
			try
			{
				text = GetQuickLinkUrl(web, val2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (string.IsNullOrEmpty(text))
		{
			_context.Error.SendTraceTag(2433090u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Could not retrieve QuickLaunch link.");
			return;
		}
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		SPNavigationNode quickLinkForUrl = GetQuickLinkForUrl(web, text);
		if (quickLinkForUrl != null)
		{
			quickLaunch.Delete(quickLinkForUrl);
			quickLinkForUrl.Delete();
			web.Update();
		}
		quickLinkForUrl = new SPNavigationNode("$Resources:pwafeatures,ProjectSite_ProjectDetails_LinkTitle", text, true);
		quickLinkForUrl = quickLaunch.AddAsLast(quickLinkForUrl);
	}

	public static string GetQuickLinkUrl(SPWeb web, SPWeb pwaWeb)
	{
		if (web == null || pwaWeb == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = web.AllProperties["MSPWAPROJUID"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		stringBuilder.AppendFormat("{0}/ProjectDrillDown.aspx?{1}={2}&ret=1", pwaWeb.ServerRelativeUrl, "ProjUid", text.ToLower(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	public static SPNavigationNode GetQuickLinkForUrl(SPWeb web, string linkUrl)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		string text = linkUrl.Split('?')[0];
		foreach (SPNavigationNode item in (SPBaseCollection)web.Navigation.QuickLaunch)
		{
			SPNavigationNode val = item;
			if (linkUrl.Equals(val.Url, StringComparison.OrdinalIgnoreCase) || text.Equals(val.Url, StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}
}
