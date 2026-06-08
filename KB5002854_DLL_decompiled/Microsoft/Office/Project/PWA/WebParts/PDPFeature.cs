using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.ProjectDetailPagesCore;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PDPFeature : Control, ICallbackEventHandler
{
	private class CallbackResultTypes
	{
		public const string SuccessPrefix = "s";

		public const string InlineErrorPrefix = "e";

		public const string InlineWarningPrefix = "w";

		public const string ErrorDialogPrefix = "d";

		public const string ErrorDialogWithRefreshPrefix = "r";

		public static string BuildJavaScriptPrefixDefinition()
		{
			return string.Format("var CallbackResultPrefix = {{ Success: '{0}', InlineError: '{1}', InlineWarning: '{2}', ErrorDialog: '{3}', ErrorDialogWRefresh: '{4}' }};{5}", "s", "e", "w", "d", "r", Environment.NewLine);
		}

		private CallbackResultTypes()
		{
		}
	}

	private const string PDPEditDescription = "PWA PDP Edit";

	private const string READLASTPDPSTATUS_DATASET = "ProjectStatusDataSet";

	private const string READLASTPDPSTATUS_TABLENAMESPACE = "Microsoft.Office.Project.Server";

	private const string READLASTPDPSTATUS_AMOUNTOFWORK = "AmountOfWorkTable";

	private const string READLASTPDPSTATUS_AMOUNTOFWORK_CANCELED = "Canceled";

	private const string READLASTPDPSTATUS_AMOUNTOFWORK_REMAINING = "Remaining";

	private const string READLASTPDPSTATUS_PROJECTSTATUS = "ProjectStatusTable";

	private const string READLASTPDPSTATUS_PROJECTSTATUS_OPERATION = "Operation";

	private const string READLASTPDPSTATUS_PROJECTSTATUS_PDP_UID = "PDPUid";

	private Guid projUid;

	private Guid currentStageUid;

	private List<IPWAPDPPart> pdpParts;

	private int returnLocation;

	private bool bOtherPDPSavePending;

	private bool bWaitForExternalApproval;

	private bool bCreateMode;

	private bool bSaveEnabled = true;

	private bool bErrorSeen;

	private bool bSeeSubmit;

	private string stageSubmitDescription;

	private bool? bHasChangeWorkflowGlobalPermission;

	private bool? bHasManageWorkflowGlobalPermission;

	private bool? bHasManageWSSGlobalPermission;

	private bool? bHasViewTeamBuilderGlobalPermission;

	private bool? bHasViewResourcePlanGlobalPermission;

	private bool? bHasViewProjectViewGlobalPermission;

	private bool? bHasViewApprovalsGlobalPermission;

	private bool? bHasPublishPermissions;

	private bool? bHasOpenProjectPermission;

	private bool? bHasViewDetailsPermission;

	private bool? bHasSaveProjectPermission;

	private bool? bHasEditProjectPropertiesPermission;

	private StringBuilder sbOnLoad;

	private bool bNextStepRequiresCheckin;

	private bool _SPRibbonScriptRegistered;

	private string stageName;

	private PDPFeatureInformationDataSet pdpStageDataSet;

	private PDPFeatureInfo featureInfo;

	private string eptName;

	private RibbonTab visibleTabId;

	private PDPProjectInfo projectInfo;

	private ProjectEditState editState;

	private PDPItem[] visiblePdps;

	private string projCurrency;

	private int amountOfPendingQueueWork;

	private bool bUserHasOpenProjectPermission;

	private Lazy<bool> _hasMppInDocLib;

	private PJContext _pjContext;

	private WorkflowStageSummaryData currentStageData;

	private Guid lastViewedPdp = Guid.Empty;

	private bool bWarnOnly;

	private Exception exc;

	private string _returnMsg;

	private string eventArg;

	private PSErrorInfo[] errors;

	private HtmlErrorDialog htmlErrorDialog;

	private SPRibbon _Ribbon;

	public PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl(this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
	}

	private SPWebPartManager WebPartManager
	{
		get
		{
			WebPartManager currentWebPartManager = System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
			return (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		}
	}

	public Guid ProjectUid => projUid;

	public int ReturnLocation => returnLocation;

	public bool HasSavePermissions => bSaveEnabled;

	public bool HasMppInDocLib
	{
		get
		{
			if (!InVisibilityMode)
			{
				return false;
			}
			return _hasMppInDocLib.Value;
		}
	}

	public bool InVisibilityMode { get; set; }

	public bool HasChangeWorkflowGlobalPermission
	{
		get
		{
			if (!bHasChangeWorkflowGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasChangeWorkflowGlobalPermission.Value;
		}
	}

	public bool HasManageWorkflowGlobalPermission
	{
		get
		{
			if (!bHasManageWorkflowGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasManageWorkflowGlobalPermission.Value;
		}
	}

	public bool HasManageWSSGlobalPermission
	{
		get
		{
			if (!bHasManageWSSGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasManageWSSGlobalPermission.Value;
		}
	}

	public bool HasViewTeamBuilderGlobalPermission
	{
		get
		{
			if (!bHasViewTeamBuilderGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasViewTeamBuilderGlobalPermission.Value;
		}
	}

	public bool HasResourcePlanGlobalPermission
	{
		get
		{
			if (!bHasViewResourcePlanGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasViewResourcePlanGlobalPermission.Value;
		}
	}

	public bool HasViewProjectViewGlobalPermission
	{
		get
		{
			if (!bHasViewProjectViewGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasViewProjectViewGlobalPermission.Value;
		}
	}

	public bool HasViewAprovalsGlobalPermission
	{
		get
		{
			if (!bHasViewApprovalsGlobalPermission.HasValue)
			{
				ObtainGlobalPermissions();
			}
			return bHasViewApprovalsGlobalPermission.Value;
		}
	}

	public bool HasPublishPermissions
	{
		get
		{
			if (!bHasPublishPermissions.HasValue)
			{
				ObtainCategoryPermissions();
			}
			return bHasPublishPermissions.Value;
		}
	}

	public bool HasOpenProjectPermission
	{
		get
		{
			if (!bHasOpenProjectPermission.HasValue)
			{
				ObtainCategoryPermissions();
			}
			return bHasOpenProjectPermission.Value;
		}
	}

	public bool HasViewDetailsPermission
	{
		get
		{
			if (!bHasViewDetailsPermission.HasValue)
			{
				ObtainCategoryPermissions();
			}
			return bHasViewDetailsPermission.Value;
		}
	}

	public string ProjectCurrency
	{
		get
		{
			if (projCurrency == null)
			{
				ObtainProjectCurrency();
			}
			return projCurrency;
		}
	}

	public bool HasSaveProjectPermission
	{
		get
		{
			if (!bHasSaveProjectPermission.HasValue)
			{
				ObtainCategoryPermissions();
			}
			return bHasSaveProjectPermission.Value;
		}
	}

	public bool HasEditProjectPropertiesPermission
	{
		get
		{
			if (!bHasEditProjectPropertiesPermission.HasValue)
			{
				ObtainCategoryPermissions();
			}
			return bHasEditProjectPropertiesPermission.Value;
		}
	}

	private ProjectEditState ProjCheckoutState
	{
		get
		{
			if (editState == null)
			{
				editState = ProjectEditState.GetEmptyInstance();
			}
			return editState;
		}
	}

	internal PDPProjectInfo CurProject
	{
		get
		{
			if (projectInfo == null)
			{
				projectInfo = PDPProjectInfo.GetEmptyInstance(PjContext);
			}
			return projectInfo;
		}
	}

	private string CurProjectLastSaveTime => JsonUtility.DateTicksToJsTicks(CurProject.LastSavedTime.Ticks).ToString(CultureInfo.InvariantCulture);

	public bool IsCheckedOutByYou => ProjCheckoutState.CheckedOutByCurrentUser;

	public string ProjectName => CurProject.ProjectName;

	public long ProjectRevision => CurProject.Revision;

	internal WorkflowStageSummaryData CurrentStageData
	{
		get
		{
			if (currentStageData == null)
			{
				if (projUid.Equals(Guid.Empty))
				{
					InitializeCurrentStageData(null);
				}
				else
				{
					WorkflowDataSet dsWorkflow = PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projUid, readAllStagesAndPhases: true);
					InitializeCurrentStageData(WorkflowStatus.FindCurrentStage(dsWorkflow));
				}
			}
			return currentStageData;
		}
	}

	public PDPFeatureInformationDataSet PDPStageDataSet => pdpStageDataSet;

	public PDPFeatureInfo PDPFeatureInfo => featureInfo;

	public string EptName
	{
		get
		{
			if (!string.IsNullOrEmpty(eptName))
			{
				return eptName;
			}
			return string.Empty;
		}
	}

	private bool IsManagingPDPDocuments
	{
		get
		{
			if (!IsCreateMode(Page))
			{
				return Guid.Empty.Equals(ProjectUid);
			}
			return false;
		}
	}

	public SPRibbon Ribbon
	{
		get
		{
			return _Ribbon;
		}
		set
		{
			_Ribbon = value;
		}
	}

	private void ObtainCategoryPermissions()
	{
		PermissionBitmask projectPermissions = PjContext.Security.GetProjectPermissions(projUid);
		bHasPublishPermissions = projectPermissions[PSSecurityCategoryPermission.PublishProject];
		bHasOpenProjectPermission = projectPermissions[PSSecurityCategoryPermission.OpenProject];
		bHasViewDetailsPermission = projectPermissions[PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter];
		bHasSaveProjectPermission = projectPermissions[PSSecurityCategoryPermission.SaveProject];
		bHasEditProjectPropertiesPermission = projectPermissions[PSSecurityCategoryPermission.EditProjectProperties];
	}

	private void ObtainGlobalPermissions()
	{
		PermissionBitmask globalPermissions = PjContext.Security.GetGlobalPermissions();
		bHasChangeWorkflowGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ChangeWorkflow];
		bHasManageWorkflowGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ManageWorkflow];
		bHasManageWSSGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ManageWindowsSharePointServices];
		bHasViewTeamBuilderGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ViewTeamBuilder];
		bHasViewResourcePlanGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ViewResourcePlan];
		bHasViewProjectViewGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ViewProjectView];
		bHasViewApprovalsGlobalPermission = globalPermissions[PSSecurityGlobalPermission.ViewApprovals];
	}

	private void ObtainProjectCurrency()
	{
		if (projUid != Guid.Empty)
		{
			projCurrency = PjContext.PSI.PWAWebService.ProjectGetProjectCurrency(projUid);
		}
		else
		{
			projCurrency = PjContext.ServerCurrency;
		}
	}

	public static PDPFeature GetCurrent(Page page)
	{
		if (page == null || page.Items == null)
		{
			return null;
		}
		return (PDPFeature)page.Items[typeof(PDPFeature)];
	}

	public static bool IsCreateMode(Page page)
	{
		if (page == null)
		{
			return false;
		}
		string qS = PJUtility.GetQS(page.Request, "NewProject");
		if (!string.IsNullOrEmpty(qS) && string.Compare(qS, "Yes", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	private void InitializeCurrentStageData(WorkflowDataSet.WorkflowStatusRow currentStage)
	{
		currentStageData = WorkflowStageSummaryData.GetInstance(currentStage, PjContext);
	}

	private void RememberProjectPageIfNeeded()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - RememberProjectPageIfNeeded");
		try
		{
			if (bCreateMode || Guid.Empty.Equals(ProjectUid))
			{
				lastViewedPdp = Guid.Empty;
				return;
			}
			Guid uniqueId = SPContext.Current.ListItem.UniqueId;
			if (!uniqueId.Equals(lastViewedPdp))
			{
				UpdateLastViewedPdpForProject(uniqueId);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateLastViewedPdpForProject(Guid pdpGuid)
	{
		lastViewedPdp = pdpGuid;
		string propname = "PDPPages_LastViewed_PDP_For_" + ProjectUid.ToString();
		PjContext.PSI.PWAWebService.AdminSetUserProperty(propname, lastViewedPdp.ToString(), null);
	}

	internal static Guid ReadQueryStringParam(Page page, string paramName)
	{
		Guid result = Guid.Empty;
		if (page == null)
		{
			return result;
		}
		string text = PJUtility.GetQS(page.Request, paramName);
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				if (text.EndsWith("#", StringComparison.Ordinal))
				{
					text = text.Substring(0, text.Length - 1);
				}
				result = new Guid(text);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - OnInit");
		try
		{
			if (!IsPageInPDPContext(Page))
			{
				base.OnInit(e);
				return;
			}
			ULS.SendTraceTag(1713480u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "PDPFeature.OnInit");
			try
			{
				_pjContext = PJContext.GetContext(isWebServiceCall: false, ignoreCachedContext: false);
			}
			catch (ProjectServerUnauthorizedAccessException)
			{
				PJUtility.HandleFailedPwaAuth();
				return;
			}
			PJUtility.PerformGregorianCalendarCheck(PjContext);
			projUid = ReadQueryStringParam(Page, "ProjUid");
			bCreateMode = IsCreateMode(Page);
			if (!bCreateMode && ((projUid != Guid.Empty && !HasOpenProjectPermission && (!HasViewDetailsPermission || !HasViewProjectViewGlobalPermission)) || (projUid == Guid.Empty && !HasManageWorkflowGlobalPermission)))
			{
				ULS.SendTraceTag(17839170u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "User does not have proper permissions for this page");
				PJUtility.HandleFailedPwaAuth();
				return;
			}
			returnLocation = PJUtility.GetQSNumber(Page.Request, "ret", 0);
			if (projUid != Guid.Empty)
			{
				featureInfo = PjContext.PSI.PWAWebService.WorkflowGetPDPFeatureInformation(projUid);
				if (featureInfo != null)
				{
					InVisibilityMode = featureInfo.ProjectDS.Project[0].PROJ_IS_TASK_LIST;
				}
				visiblePdps = (from item in PjContext.PSI.PWAWebService.WorkflowReadPDPsForProject(projUid)
					orderby item.IsWorkflowStatusPdp descending, row.Index
					where null != item
					select item).ToArray();
			}
			_hasMppInDocLib = new Lazy<bool>(() => PjContext.PSI.PWAWebService.ProjectHasMppInDocLib(projUid));
			if (bCreateMode)
			{
				eptName = GetEptName(PjContext, Page);
			}
			base.OnInit(e);
			Page.Items[typeof(PDPFeature)] = this;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - OnLoad");
		try
		{
			base.OnLoad(e);
			if (!IsPageInPDPContext(Page))
			{
				return;
			}
			bool flag = true;
			currentStageUid = Guid.Empty;
			if (Page.IsCallback)
			{
				return;
			}
			pdpParts = new List<IPWAPDPPart>();
			if (projUid != Guid.Empty || bCreateMode)
			{
				DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
				string text = PJUtility.FormatString("var g_sJobStatusFromDate = '{0}';\r\n                var g_sJobStatusToDate = '{1}';", (currentLocalDateTime - new TimeSpan(7, 0, 0, 0)).ToString("s", CultureInfo.InvariantCulture), (currentLocalDateTime + new TimeSpan(1, 0, 0, 0)).ToString("s", CultureInfo.InvariantCulture));
				SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "ReadProjectJobStatusScript", text);
			}
			if (projUid != Guid.Empty)
			{
				try
				{
					GetCurrentStageUid(featureInfo);
					bSeeSubmit = false;
					projectInfo = PDPProjectInfo.GetInstance(featureInfo.ProjectDS.Project[0], PjContext, PjContext);
					editState = ProjectEditState.GetInstance(projectInfo, PjContext.UserGuid, ProjectDetailPages.PDP_SESSION_GUID);
					if (featureInfo.WorkflowDS.WorkflowInstance.Rows.Count > 0)
					{
						eptName = featureInfo.WorkflowDS.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME;
					}
					foreach (WorkflowDataSet.WorkflowStatusRow item in featureInfo.WorkflowDS.WorkflowStatus)
					{
						if (currentStageUid.Equals(item.STAGE_UID))
						{
							bNextStepRequiresCheckin = featureInfo.WorkflowDS.WorkflowStage.FindBySTAGE_UID(item.STAGE_UID).CHECKIN_REQUIRED;
							if (item.STAGE_STATUS == 1 && (item.IsSUBMITTED_DATENull() ? DateTime.MinValue : item.SUBMITTED_DATE).CompareTo(item.WORKFLOW_MOD_DATE) < 0)
							{
								bSeeSubmit = true;
								break;
							}
						}
					}
					InitializeSubmitDescriptionForCurrentStage(featureInfo.WorkflowDS);
					if (featureInfo.WorkflowDS.WorkflowInstance.Count < 1 || featureInfo.WorkflowDS.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
					{
						flag = false;
					}
					if (Page.Request.QueryString["Checkout"] != null && InVisibilityMode)
					{
						bErrorSeen = true;
					}
					bUserHasOpenProjectPermission = featureInfo.HasOpenProjectPermission;
				}
				catch (SoapException e2)
				{
					projUid = Guid.Empty;
					PSErrorInfo[] allErrors = new PSClientError(e2).GetAllErrors();
					string text2 = null;
					if (allErrors[0].ErrId == PSErrorID.ProjectDoesNotExist)
					{
						text2 = PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTDOESNOTEXIST");
					}
					if (allErrors[0].ErrId == PSErrorID.ProjectNotFound)
					{
						text2 = PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTFOUND");
					}
					if (allErrors[0].ErrId == PSErrorID.GeneralSecurityAccessDenied)
					{
						text2 = PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED");
					}
					if (allErrors[0].ErrId == PSErrorID.ProjectHasWriteLock)
					{
						text2 = PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASWRITELOCK");
					}
					if (!string.IsNullOrEmpty(text2))
					{
						bErrorSeen = true;
						AddWorkspaceOnLoadStatement("PDPInfrastructure.AddError(\"" + text2 + "\");\n");
					}
				}
			}
			if (WizardControl.IsWizardPage(Page))
			{
				WizardControl.RegisterWizardIntegrationScript(Page, ClientID);
			}
			else
			{
				visibleTabId = GetVisibleTab(bCreateMode, flag);
				List<RibbonItem> list = new List<RibbonItem>();
				list.Add(RibbonItem.Ribbon_ContextualTabs_ProjectDrilldown_Options_GoTo);
				List<RibbonItem> list2 = list;
				if (!flag)
				{
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_Workflow);
				}
				if (PjContext.PSI.SecurityWebService.ReadPermissionMode() == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
				{
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionAndResourcePlanVisible);
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionVisible);
				}
				else
				{
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionAndResourcePlanGone);
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToResourcePlanVisible);
				}
				if (PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
				{
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionAndResourcePlanVisible);
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToResourcePlanVisible);
				}
				else
				{
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionVisible);
					list2.Add(RibbonItem.Ribbon_Tabs_PDP_Home_GoToProjectPermissionAndResourcePlanGone);
				}
				RibbonInitializer ribbonInitializer = new RibbonInitializer(Page);
				ribbonInitializer.InitialTab = visibleTabId;
				ribbonInitializer.VisibleTabs = new RibbonTab[1] { visibleTabId };
				ribbonInitializer.TrimmedItems = list2.ToArray();
				ribbonInitializer.Initialize(PjContext);
			}
			if (!_SPRibbonScriptRegistered)
			{
				string stmt = PJUtility.FormatString("\r\ng_ProjectDetailPagesComponent = new ProjectServer.Ribbon.ProjectDetailPagesComponent(" + (bCreateMode ? 1 : (flag ? 3 : 2)) + ", unescape('{0}'));\r\nProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(g_ProjectDetailPagesComponent);\r\n        ", PJUtility.PJEscape(PjContext.SitePath));
				AddWorkspaceOnLoadStatement(stmt);
				_SPRibbonScriptRegistered = true;
			}
			EnumWebParts();
			CheckForPendingPDPSaveAndCheckinOperation();
			bool flag2 = CanProjectBeEdited();
			bool flag3 = PjContext != null && PjContext.IsReadOnly;
			foreach (IPWAPDPPart pdpPart in pdpParts)
			{
				if (pdpPart is ProjectFieldPartBase)
				{
					pdpPart.Editable = flag2 || (!ProjCheckoutState.CheckedOut && !bOtherPDPSavePending && !flag3 && InVisibilityMode && !HasMppInDocLib);
				}
				else
				{
					pdpPart.Editable = flag2;
				}
				pdpPart.PDPUid = SPContext.Current.ListItem.UniqueId;
				pdpPart.DataStore = ((!IsCheckedOutByYou) ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
			}
			((WebPartManager)(object)WebPartManager).WebPartAdded += WebPartManager_WebPartAdded;
			((WebPartManager)(object)WebPartManager).WebPartClosed += WebPartManager_WebPartClosed;
			((WebPartManager)(object)WebPartManager).WebPartDeleted += WebPartManager_WebPartDeleted;
			PJUtility.SetNoCacheHttpResponse(Page.Response);
			PjContext.SetExtraCookies();
			if (!bCreateMode && projUid != Guid.Empty && !bErrorSeen)
			{
				string text3 = JsonUtility.DateTicksToJsTicks(CurProject.LastSavedTime.Ticks).ToString(CultureInfo.InvariantCulture);
				AddWorkspaceOnLoadStatement(" PDPInfrastructure.UpdateProjectStatus(" + text3 + ");");
			}
			PJUtility.RegisterPWAClientGlobalVariables(Page, PjContext);
			PJUtility.RegisterWCAlertScript(Page, PjContext);
			PJUtility.RegisterDelegateScripts(Page, PjContext);
			PJUtility.RegisterReadOnlyStatusBarScripts(Page, PjContext);
			PJUtility.SetShortcutIcon(Page);
			PJUtility.SetBrowserPinnedTiles(Page);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (((WebPartManager)(object)WebPartManager).DisplayMode != System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode || SPContext.Current.ListItem == null)
		{
			return;
		}
		SPMonitoredScope val2 = new SPMonitoredScope("PDPFeature - ProjectPDPInfoLog");
		try
		{
			foreach (Control webPart in ((WebPartManager)(object)WebPartManager).WebParts)
			{
				LogPDPWebPartToSlapi(webPart);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void LogPDPWebPartToSlapi(Control webPartControl)
	{
		ProjectPDPInfoLog projectPDPInfoLog = new ProjectPDPInfoLog();
		projectPDPInfoLog.SiteId = PjContext.Site.ID;
		projectPDPInfoLog.WebId = PjContext.Web.ID;
		projectPDPInfoLog.ProjectId = ProjectUid;
		projectPDPInfoLog.PDPId = SPContext.Current.ListItem.UniqueId;
		projectPDPInfoLog.PDPName = null;
		projectPDPInfoLog.PDPWebPartId = webPartControl.ID;
		projectPDPInfoLog.PDPWebPartTypeName = webPartControl.GetType().Name;
		projectPDPInfoLog.SiteUrl = null;
		if (!(webPartControl is IPWAPDPPart))
		{
			projectPDPInfoLog.IsProjectWebPart = false;
			projectPDPInfoLog.PDPFieldCount = 0;
		}
		else
		{
			projectPDPInfoLog.IsProjectWebPart = true;
			if (webPartControl is ProjectFieldPartBase)
			{
				projectPDPInfoLog.PDPFieldCount = (webPartControl as ProjectFieldPartBase).FieldList.Count();
			}
			else
			{
				projectPDPInfoLog.PDPFieldCount = 0;
			}
		}
		string text = "PJO_PWA_" + (projectPDPInfoLog.IsProjectWebPart ? projectPDPInfoLog.PDPWebPartTypeName : "CustomWebPart") + "_PageLoad";
		SPUserEngagement.WriteLog(text, (Dictionary<string, object>)null);
		PSUtility.WriteSLAPILogNoThrowForUnitTests(projectPDPInfoLog);
	}

	private bool CanProjectBeEdited()
	{
		if (PjContext == null || !PjContext.IsReadOnly)
		{
			if (!bCreateMode)
			{
				if (ProjCheckoutState.CheckedOutByCurrentUser)
				{
					return !bOtherPDPSavePending;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void CheckForPendingPDPSaveAndCheckinOperation()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - CheckForPendingPDPSaveAndCheckinOperation");
		try
		{
			bOtherPDPSavePending = false;
			bool canceled = false;
			amountOfPendingQueueWork = 0;
			if (ProjectUid != Guid.Empty && ProjCheckoutState.CheckedOut)
			{
				DataSet dataSet = PjContext.PSI.PWAWebService.ProjectReadLastPdpSavedAndCheckinStatus(ProjectUid, includePDPStatus: true);
				amountOfPendingQueueWork = AmountOfQueueWorkPending(dataSet, out canceled);
				if (!dataSet.Tables.Contains("ProjectStatusTable", "Microsoft.Office.Project.Server"))
				{
					return;
				}
				DataTable dataTable = dataSet.Tables["ProjectStatusTable", "Microsoft.Office.Project.Server"];
				if (dataTable.Rows.OfType<DataRow>().Any((DataRow row) => PSDataTable.GetColumnAsInt32(row, "Operation") == 21))
				{
					AddWorkspaceOnLoadStatement("window.setTimeout(PDPInfrastructure.ShowCheckinPendingMessage, 10);");
					return;
				}
				Guid[] array = (from row in dataTable.Rows.OfType<DataRow>()
					where PSDataTable.GetColumnAsInt32(row, "Operation") == 28
					select PSDataTable.GetColumnAsGuid(row, "PDPUid")).ToArray();
				if (array.Length == 1)
				{
					bOtherPDPSavePending = array[0] != SPContext.Current.ListItem.UniqueId;
					StartWaitingForBackgroundSaveOnLoad();
				}
				else if (amountOfPendingQueueWork != 0)
				{
					bOtherPDPSavePending = true;
					StartWaitingForBackgroundSaveOnLoad();
				}
				else if (canceled)
				{
					StartWaitingForBackgroundSaveOnLoad();
				}
			}
			else
			{
				amountOfPendingQueueWork = AmountOfQueueWorkPending(out canceled);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void StartWaitingForBackgroundSaveOnLoad()
	{
		AddWorkspaceOnLoadStatement("window.setTimeout(PDPInfrastructure.StartWaitingForQueue, 10);");
	}

	private RibbonTab GetVisibleTab(bool bCreateMode, bool bWorkflowDefined)
	{
		if (IsManagingPDPDocuments)
		{
			return RibbonTab.SPRibbon_ReadTabId;
		}
		if (bCreateMode)
		{
			return RibbonTab.Ribbon_Tabs_PDPCreate_Home;
		}
		return RibbonTab.Ribbon_Tabs_PDP_Home;
	}

	private void InitializeSubmitDescriptionForCurrentStage(WorkflowDataSet dsWF)
	{
		WorkflowDataSet.WorkflowStatusRow workflowStatusRow = WorkflowStatus.FindCurrentStage(dsWF);
		if (workflowStatusRow != null)
		{
			InitializeCurrentStageData(workflowStatusRow);
			WorkflowDataSet.WorkflowStageRow workflowStageRow = dsWF.WorkflowStage.FindBySTAGE_UID(workflowStatusRow.STAGE_UID);
			if (workflowStageRow != null && !workflowStageRow.IsSTAGE_SUBMIT_DESCRIPTIONNull())
			{
				stageSubmitDescription = workflowStageRow.STAGE_SUBMIT_DESCRIPTION;
				return;
			}
		}
		stageSubmitDescription = string.Empty;
	}

	private void GetCurrentStageUid(PDPFeatureInfo featureInfo)
	{
		pdpStageDataSet = featureInfo?.PDPFeatureDS;
		if (pdpStageDataSet != null && pdpStageDataSet.StageInformation.Count > 0)
		{
			currentStageUid = pdpStageDataSet.StageInformation[0].STAGE_UID;
		}
	}

	private void EnableDisableRibbon(bool bIsDesignMode)
	{
		bool bEditBtnDisabled = true;
		bool flag = true;
		bool flag2 = true;
		bool bPreviousNextBtnDisabled = true;
		bool bStatusBtnDisabled = true;
		bool bSubmitBtnDisabled = true;
		bool bOptionsBtnDisabled = true;
		bool bGotoGroupDisabled = true;
		if (bCreateMode)
		{
			flag = bIsDesignMode;
			flag2 = bIsDesignMode;
		}
		else if (InVisibilityMode)
		{
			flag = bIsDesignMode || projUid.Equals(Guid.Empty) || bOtherPDPSavePending || ProjCheckoutState.CheckedOut || !HasSavePermissions || HasMppInDocLib;
			flag2 = bIsDesignMode || projUid.Equals(Guid.Empty);
			bGotoGroupDisabled = bIsDesignMode || projUid.Equals(Guid.Empty);
			bPreviousNextBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty);
		}
		else
		{
			bEditBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty) || bOtherPDPSavePending || !ProjCheckoutState.UserMayCheckout || (!HasSaveProjectPermission && !HasEditProjectPropertiesPermission);
			flag = bIsDesignMode || projUid.Equals(Guid.Empty) || bOtherPDPSavePending || !ProjCheckoutState.CheckedOutByCurrentUser || !HasSavePermissions;
			flag2 = bIsDesignMode || projUid.Equals(Guid.Empty);
			bPreviousNextBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty);
			bStatusBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty);
			bSubmitBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty) || bOtherPDPSavePending || !ProjCheckoutState.CheckedOutByCurrentUser || !bSeeSubmit || bWaitForExternalApproval;
			bOptionsBtnDisabled = bIsDesignMode || projUid.Equals(Guid.Empty) || !HasChangeWorkflowGlobalPermission;
			bGotoGroupDisabled = bIsDesignMode || projUid.Equals(Guid.Empty);
		}
		AddInitialButtonStates(bEditBtnDisabled, flag, flag2, bPreviousNextBtnDisabled, bStatusBtnDisabled, bSubmitBtnDisabled, bOptionsBtnDisabled, bGotoGroupDisabled);
		AddWorkspaceOnLoadStatement("PDPButton.EnableButtons(true);\n");
	}

	private void AddInitialButtonStates(bool bEditBtnDisabled, bool bSaveBtnDisabled, bool bCloseBtnDisabled, bool bPreviousNextBtnDisabled, bool bStatusBtnDisabled, bool bSubmitBtnDisabled, bool bOptionsBtnDisabled, bool bGotoGroupDisabled)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var PDPDisabledButtons = { ");
		stringBuilder.AppendFormat("Edit : {0},", BooleanToJavaScript(bEditBtnDisabled));
		stringBuilder.AppendFormat("Save : {0},", BooleanToJavaScript(bSaveBtnDisabled));
		stringBuilder.AppendFormat("Close : {0},", BooleanToJavaScript(bCloseBtnDisabled));
		stringBuilder.AppendFormat("PrevAndNext : {0},", BooleanToJavaScript(bPreviousNextBtnDisabled));
		stringBuilder.AppendFormat("Status : {0},", BooleanToJavaScript(bStatusBtnDisabled));
		stringBuilder.AppendFormat("Submit : {0},", BooleanToJavaScript(bSubmitBtnDisabled));
		stringBuilder.AppendFormat("Options : {0},", BooleanToJavaScript(bOptionsBtnDisabled));
		stringBuilder.AppendFormat("GotoGroup : {0} }};{1}", BooleanToJavaScript(bGotoGroupDisabled), Environment.NewLine);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "DisabledButtonsInfo", stringBuilder.ToString());
	}

	internal static string BooleanToJavaScript(bool boolValue)
	{
		if (boolValue)
		{
			return "true";
		}
		return "false";
	}

	private string SetPageTitle()
	{
		SPListItem listItem = SPContext.Current.ListItem;
		if (listItem == null)
		{
			return string.Empty;
		}
		SPList list = SPContext.Current.List;
		if (list == null || list.Title == null)
		{
			return string.Empty;
		}
		string title = list.Title;
		string displayName = PDPSharePointItem.GetDisplayName(listItem);
		string text = SPHttpUtility.HtmlEncode(displayName);
		Page.Title = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? displayName : text);
		SPContext.Current.ListItemDisplayName = displayName;
		ReplaceListItemBaseNameInTitle(title, KillSwitch.XSSPdpTitleKillSwitch_IsActivated ? displayName : text);
		return displayName;
	}

	private void ReplaceListItemBaseNameInTitle(string listTitle, string pdpTitle)
	{
		LiteralControl literalControl = new LiteralControl(pdpTitle);
		literalControl.Text = PJUtility.GetLocalizedString("PDP_LIST_TITLE_WITH_PDP_TITLE", listTitle, pdpTitle);
		Control control = Page.Master.FindControl("PlaceHolderPageTitle");
		if (control != null && control.Controls != null)
		{
			control.Controls.Clear();
			control.Controls.Add(literalControl);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (IsRenderingForPDPPage())
		{
			ScriptLink.EnableScriptGlobalization = true;
			PerformPDPPagePreRender();
		}
	}

	public static bool IsPageInPDPContext(Page page)
	{
		return page.Request.FilePath.ToLowerInvariant().Contains("Project Detail Pages".ToLowerInvariant());
	}

	private bool IsRenderingForPDPPage()
	{
		if (IsPageInPDPContext(Page))
		{
			return true;
		}
		if (sbOnLoad != null)
		{
			sbOnLoad.Append("\n}");
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "onBodyLoad", sbOnLoad.ToString());
		}
		return false;
	}

	private bool ValidatePDPForProject()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - ValidatePDPForProject");
		try
		{
			if (Guid.Empty == ProjectUid)
			{
				return true;
			}
			return visiblePdps.Any((PDPItem item) => IsPDPCurrentPage(item));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PerformPDPPagePreRender()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - PerformPDPPagePreRender");
		try
		{
			if (!ValidatePDPForProject())
			{
				PjContext.RedirectWebPartPage("projectdrilldown.aspx?ProjUid=" + ProjectUid.ToString());
				return;
			}
			RememberProjectPageIfNeeded();
			string text = SetPageTitle();
			if (((WebPartManager)(object)WebPartManager).DisplayMode != System.Web.UI.WebControls.WebParts.WebPartManager.DesignDisplayMode)
			{
				StringBuilder stringBuilder = new StringBuilder();
				bSaveEnabled = false;
				bool flag = false;
				for (int i = 0; i < pdpParts.Count; i++)
				{
					if (((Control)pdpParts[i]).Page != null)
					{
						stringBuilder.AppendFormat("WPDP_{0},\n", ((Control)pdpParts[i]).ClientID);
						if (!bSaveEnabled && pdpParts[i].SaveEnabled)
						{
							bSaveEnabled = true;
						}
						if (!flag && pdpParts[i].HasRequiredFields)
						{
							flag = true;
							DisplayRequiredFieldLegend();
						}
					}
				}
				if (stringBuilder.Length > 2)
				{
					SPPageContentManager.RegisterArrayDeclaration((Control)this, "WPDPParts", stringBuilder.Remove(stringBuilder.Length - 2, 2).ToString());
				}
			}
			AddInlineErrorControls();
			if (((WebPartManager)(object)WebPartManager).DisplayMode == System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode)
			{
				EnableDisableRibbon(bIsDesignMode: false);
			}
			if (sbOnLoad != null)
			{
				sbOnLoad.Append("\n}");
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "onBodyLoad", sbOnLoad.ToString());
			}
			foreach (Control webPart in ((WebPartManager)(object)WebPartManager).WebParts)
			{
				TitleBarWebPart val2 = (TitleBarWebPart)(object)((webPart is TitleBarWebPart) ? webPart : null);
				if (val2 != null && ((WebPartManager)(object)WebPartManager).DisplayMode != System.Web.UI.WebControls.WebParts.WebPartManager.DesignDisplayMode)
				{
					if (!bCreateMode)
					{
						if (!string.IsNullOrEmpty(ProjectName))
						{
							val2.HeaderTitle = PJUtility.GetLocalizedString("PDP_TITLE_WITH_PROJECT_NAME", text, ProjectName);
							string text2 = PJUtility.PWAImagePath("SiteIcon.png");
							string siteLogoUrl = PjContext.Web.SiteLogoUrl;
							if (!string.IsNullOrEmpty(siteLogoUrl) && siteLogoUrl.Equals(text2, StringComparison.InvariantCultureIgnoreCase))
							{
								val2.Image = SPUtility.GetThemedImageUrl(text2, "pwasiteicon");
							}
							else
							{
								val2.Image = siteLogoUrl;
							}
						}
					}
					else if (!string.IsNullOrEmpty(eptName))
					{
						val2.HeaderTitle = PJUtility.GetLocalizedString("PDP_TITLE_NEW_WITH_PROJECT_TYPE", text, eptName);
					}
				}
				if (webPart is ProjectDrillDownPart)
				{
					SetStatusUpdateInfoOnProjectDrillDownPart();
				}
			}
			RenderJS();
			Control control2 = Page.Master.FindControl("PlaceHolderLeftNavBar");
			if (control2 == null)
			{
				throw new InvalidOperationException("PlaceHolderLeftNavBar not found");
			}
			EnsureLeftNavIsEnabledOnPage();
			if (!Guid.Empty.Equals(ProjectUid))
			{
				RenderNav(control2);
			}
			else if (HttpContext.Current.Session != null)
			{
				ClearExistingNavMenus(control2);
				PWAGlobalSiteMapNav.Render(control2, null);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetStatusUpdateInfoOnProjectDrillDownPart()
	{
		int submittedTransactions = 0;
		int processingTransactions = 0;
		if (HasViewAprovalsGlobalPermission && HasOpenProjectPermission)
		{
			PjContext.PSI.PWAWebService.StatusingCheckSubmittedStatusApprovals(projUid, out submittedTransactions, out processingTransactions);
		}
		if (editState.CheckedOut && !editState.CheckedOutByCurrentUser)
		{
			processingTransactions = 0;
		}
		if (editState.CheckedOutByCurrentUser)
		{
			if (submittedTransactions > 0)
			{
				SPUserEngagement.WriteLog("PJO_PWA_Schedule_StatusUpdateAlert_CheckinAndApproval_Displayed", (Dictionary<string, object>)null);
			}
			else if (processingTransactions > 0)
			{
				SPUserEngagement.WriteLog("PJO_PWA_Schedule_StatusUpdateAlert_CheckinOnly_Displayed", (Dictionary<string, object>)null);
			}
		}
		else if (submittedTransactions > 0)
		{
			SPUserEngagement.WriteLog("PJO_PWA_Schedule_StatusUpdateAlert_ApprovalOnly_Displayed", (Dictionary<string, object>)null);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.Append("var StatusUpdate = {");
		stringBuilder.AppendFormat("Submitted:{0},", submittedTransactions);
		stringBuilder.AppendFormat("Processing:{0}}};", processingTransactions);
		stringBuilder.AppendLine();
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "StatusUpdateWarning", stringBuilder.ToString());
	}

	private void EnsureLeftNavIsEnabledOnPage()
	{
		Control control = Page.Master.FindControl("PlaceHolderAdditionalPageHead");
		if (control != null)
		{
			Control control2 = control.FindControl("WebPartPageHideQLStyles");
			if (control2 != null)
			{
				control2.Visible = false;
			}
		}
	}

	private void ClearExistingNavMenus(Control leftNavBar)
	{
		if (leftNavBar == null)
		{
			return;
		}
		foreach (Control control in leftNavBar.Controls)
		{
			control.Visible = false;
		}
	}

	private void DisplayRequiredFieldLegend()
	{
		string inlineHtml = string.Format("<TABLE cellpadding=0 cellspacing=0 width='100%'><tr><td align='{0}'><span class=\"ms-formvalidation\">*</span>&nbsp;{1}</td></tr></TABLE>{2}", PjContext.LanguageDirection.right, PJUtility.GetLocalizedString("SHARED_REQUIRED_FIELD_TXT"), Environment.NewLine);
		AddHtmlToMainPlaceHolder(inlineHtml);
	}

	internal static string GetEptName(PJContext pjContext, Page webPage)
	{
		Guid guid = Guid.Empty;
		string text = PJUtility.GetQS(webPage.Request, "EntProjectTypeUid");
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				if (text.EndsWith("#", StringComparison.Ordinal))
				{
					text = text.Substring(0, text.Length - 1);
				}
				guid = new Guid(text);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		if (guid != Guid.Empty)
		{
			WorkflowDataSet workflowDataSet = pjContext.PSI.WorkflowWebService.ReadEnterpriseProjectType(guid);
			if (workflowDataSet.EnterpriseProjectType.Rows.Count > 0)
			{
				return workflowDataSet.EnterpriseProjectType[0].ENTERPRISE_PROJECT_TYPE_NAME;
			}
		}
		return string.Empty;
	}

	private void AddInlineErrorControls()
	{
		string inlineHtml = PJUtility.FormatString("<div id=\"idInlineErrorContentDiv\" aria-live=\"assertive\" role=\"alert\" class=\"ms-error\" style=\"width: 100%; padding-top: 10px; padding-bottom: 10px; padding-left: 10px; padding-right: 10px; text-align: {0}; overflow: auto; display: none;\">\r\n                  <span id=\"idInlineErrorContentSpan\"></span>\r\n               </div>", PjContext.LanguageDirection.left);
		AddHtmlToMainPlaceHolder(inlineHtml);
	}

	private void AddHtmlToMainPlaceHolder(string inlineHtml)
	{
		Control control = Page.Master.FindControl("PlaceHolderMain");
		if (control != null)
		{
			try
			{
				control.Controls.AddAt(0, new LiteralControl(inlineHtml));
			}
			catch (HttpException)
			{
			}
		}
	}

	private void EnumWebParts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Control webPart in ((WebPartManager)(object)WebPartManager).WebParts)
		{
			stringBuilder.Append(webPart.GetType().Name + ",");
			if (webPart is IPWAPDPPart item)
			{
				pdpParts.Add(item);
			}
		}
		ULS.SendTraceTag(9184216u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "WebParts : {0} found on PDP: {1}, Project: {2}, Site: {3}", stringBuilder.ToString(), Page.AppRelativeVirtualPath.Split('/').LastOrDefault(), ProjectUid, PjContext.Site.ID);
	}

	private void WebPartManager_WebPartAdded(object sender, WebPartEventArgs e)
	{
		ULS.SendTraceTag(9184217u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Added web part. ID: {0}, Type: {1}, Project: {2}, Site: {3}", e.WebPart.ID, e.WebPart.GetType().Name, ProjectUid, PjContext.Site.ID);
		if (e.WebPart is IPWAPDPPart iPWAPDPPart)
		{
			pdpParts.Add(iPWAPDPPart);
			iPWAPDPPart.Editable = CanProjectBeEdited();
			iPWAPDPPart.PDPUid = SPContext.Current.ListItem.UniqueId;
			iPWAPDPPart.DataStore = ((!IsCheckedOutByYou) ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
		}
	}

	private void WebPartManager_WebPartClosed(object sender, WebPartEventArgs e)
	{
		ULS.SendTraceTag(9184218u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Closed web part. ID: {0}, Type: {1}, Project: {2}, Site: {3}", e.WebPart.ID, e.WebPart.GetType().Name, ProjectUid, PjContext.Site.ID);
	}

	private void WebPartManager_WebPartDeleted(object sender, WebPartEventArgs e)
	{
		ULS.SendTraceTag(9184219u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Deleted web part. ID: {0}, Type: {1}, Project: {2}, Site: {3}", e.WebPart.ID, e.WebPart.GetType().Name, ProjectUid, PjContext.Site.ID);
	}

	public void AddWorkspaceOnLoadStatement(string stmt)
	{
		if (sbOnLoad == null)
		{
			sbOnLoad = new StringBuilder();
			sbOnLoad.Append("function Workspace_OnLoad() {\n");
		}
		sbOnLoad.Append(stmt);
	}

	private void RenderNav(Control leftNavCtrl)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - RenderNav");
		try
		{
			if (pdpStageDataSet != null && pdpStageDataSet.StageInformation.Count > 0)
			{
				stageName = pdpStageDataSet.StageInformation[0].STAGE_NAME;
			}
			Control control = Page.Master.FindControl("PlaceHolderTitleBreadcrumb");
			if (control != null)
			{
				control.Visible = false;
			}
			control = Page.Master.FindControl("PlaceHolderPageDescription");
			if (control != null)
			{
				control.Visible = false;
			}
			control = Page.Master.FindControl("ContentMap");
			if (control != null)
			{
				control.Visible = false;
			}
			if (IsCreateMode(Page) || ((WebPartManager)(object)WebPartManager).DisplayMode == System.Web.UI.WebControls.WebParts.WebPartManager.DesignDisplayMode)
			{
				return;
			}
			ClearExistingNavMenus(leftNavCtrl);
			PdpSiteMapProvider pdpSiteMapProvider = (string.IsNullOrEmpty(ProjectName) ? new PdpSiteMapProvider("<Error: ProjectNameMissing>") : new PdpSiteMapProvider(ProjectName));
			string variableValue = string.Empty;
			bool flag = false;
			string empty = string.Empty;
			NameValueCollection nameValueCollection = Page.Request.QueryString;
			if (Page.Request.QueryString["Checkout"] != null)
			{
				nameValueCollection = new NameValueCollection(Page.Request.QueryString);
				nameValueCollection.Remove("Checkout");
			}
			PDPItem[] array = visiblePdps;
			foreach (PDPItem pDPItem in array)
			{
				_ = pDPItem.Name;
				empty = PJUtility.BuildSiteRelativeUrl(pDPItem.Url, nameValueCollection, PjContext.Web, encode: false).ToString().ToLowerInvariant();
				if (pDPItem.IsWorkflowStatusPdp)
				{
					variableValue = empty;
					pdpSiteMapProvider.SetNotUpdateTitleUrl(empty);
				}
				else
				{
					pdpSiteMapProvider.AddToTitle(pDPItem.Name, empty);
				}
				flag = true;
			}
			if (flag)
			{
				PWAGlobalSiteMapNav.Render(leftNavCtrl, (SiteMapProvider)(object)pdpSiteMapProvider);
			}
			else
			{
				PWAGlobalSiteMapNav.Render(leftNavCtrl, null);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(BuildEscapedStringVariable("workflowStatusUrl", variableValue));
			SiteMapNode previousNode = pdpSiteMapProvider.PreviousNode;
			if (previousNode != null)
			{
				stringBuilder.Append(BuildEscapedStringVariable("g_PreviousPDPUrl", previousNode.Url));
			}
			previousNode = pdpSiteMapProvider.NextNode;
			if (previousNode != null)
			{
				stringBuilder.Append(BuildEscapedStringVariable("g_NextPDPUrl", previousNode.Url));
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "block_2", stringBuilder.ToString());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static Control CreateHorizontalLineControl()
	{
		Literal literal = new Literal();
		literal.Text = "<hr/>";
		return literal;
	}

	private bool IsPDPCurrentPage(PDPItem pdpItem)
	{
		string text = PjContext.Web.ServerRelativeUrl;
		if (string.Compare(text, "/", StringComparison.OrdinalIgnoreCase) == 0)
		{
			text = string.Empty;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			text,
			HttpUtility.UrlPathEncode(pdpItem.Url)
		});
		if (string.Compare(text2, SPAlternateUrl.ContextUri.AbsolutePath, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return string.Compare(HttpUtility.UrlPathEncode(text2), SPAlternateUrl.ContextUri.AbsolutePath, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	internal static Guid[] BuildGuidArrayFromDataSet(DataSet dsPDPs)
	{
		if (dsPDPs == null || dsPDPs.Tables[0] == null)
		{
			return new Guid[0];
		}
		Guid[] array = new Guid[dsPDPs.Tables[0].Rows.Count];
		for (int i = 0; i < dsPDPs.Tables[0].Rows.Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = PSDataTable.GetColumnAsGuid(dsPDPs.Tables[0].Rows[i], "UID");
		}
		return array;
	}

	private int AmountOfQueueWorkPending()
	{
		bool canceled = false;
		return AmountOfQueueWorkPending(out canceled);
	}

	private int AmountOfQueueWorkPending(out bool canceled)
	{
		if (ProjectUid != Guid.Empty)
		{
			DataSet ds = PjContext.PSI.PWAWebService.ProjectReadLastPdpSavedAndCheckinStatus(ProjectUid, includePDPStatus: false);
			return AmountOfQueueWorkPending(ds, out canceled);
		}
		canceled = false;
		return 0;
	}

	private static int AmountOfQueueWorkPending(DataSet ds, out bool canceled)
	{
		if (ds.Tables.Contains("AmountOfWorkTable", "Microsoft.Office.Project.Server"))
		{
			DataTable dataTable = ds.Tables["AmountOfWorkTable", "Microsoft.Office.Project.Server"];
			DataRow dataRow = dataTable.Rows.OfType<DataRow>().FirstOrDefault();
			if (dataRow != null)
			{
				canceled = PSDataTable.GetColumnAsBoolean(dataRow, "Canceled");
				return PSDataTable.GetColumnAsInt32(dataRow, "Remaining");
			}
		}
		canceled = false;
		return 0;
	}

	private string GetLastSaveTimeOfProject()
	{
		if (ProjectUid == Guid.Empty)
		{
			return "ignored";
		}
		ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectOnlyInfo(ProjectUid);
		ProjectDataSet.ProjectRow projectRow = projectDataSet.Project[0];
		return JsonUtility.DateTicksToJsTicks(projectRow.PROJ_LAST_SAVED.Ticks).ToString(CultureInfo.InvariantCulture);
	}

	private string UpdateSessionInformation()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2]
		{
			AmountOfQueueWorkPending(),
			GetLastSaveTimeOfProject()
		});
	}

	private void RenderJS()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00a2: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PDPFeature - RenderJS");
		try
		{
			string stringLiteralToEscape = string.Empty;
			if (InVisibilityMode)
			{
				ProjectWSSInfoDataSet projectWSSInfoDataSet = PjContext.PSI.WssInteropWebService.ReadWssData(projUid);
				if (projectWSSInfoDataSet.ProjWssInfo.Count > 0)
				{
					try
					{
						SPSite val2 = new SPSite(projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_URL);
						try
						{
							SPWeb val3 = val2.PJOpenWeb();
							try
							{
								SPList taskList = AdminProjectSiteAllocator.GetTaskList(val3, ensureListIsOverwritable: true);
								stringLiteralToEscape = ((taskList == null) ? val3.Url : taskList.DefaultViewUrl);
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
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(2114973u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Unable to determine the location of the list", ex2);
					}
				}
			}
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "EditStateInformation", ProjCheckoutState.BuildEditStateScript(PjContext));
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CallbackResults", CallbackResultTypes.BuildJavaScriptPrefixDefinition());
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "block_1", string.Concat(BuildEscapedStringVariable("PDP_SUBMIT_PROMPT_MESSAGE", BuildSubmitPromptMessage()), "var state = ", (IsCheckedOutByYou || bCreateMode || InVisibilityMode) ? "true" : "false", ";\r\n            var lastRev = ", ProjectRevision.ToString(CultureInfo.InvariantCulture), ";\r\n            var MSG_SPINNER = \"<img width=16 height=16 src='", PJUtility.PWAImagePath("progress.gif"), "' alt='", PJUtility.GetLocalizedString("TIMELINE_LOADING_MESSAGE"), "'/>\";\r\n            var bOtherPDP = ", bOtherPDPSavePending ? "true" : "false", ";\r\n            var bIsCreateMode = ", bCreateMode ? "true" : "false", ";\r\n\r\n            var PDP_MSG_STATUS_WITH_ERRORS = unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_BUTTON_STATUS_WITH_ERRORS")), "\");\r\n            var PDP_MSG_STATUS_SUCCESS = unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_BUTTON_STATUS_SUCCESS")), "\");\r\n            var PDP_MSG_STATUS_CANCELED = unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_BUTTON_STATUS_CANCELLED")), "\");\r\n            var PDP_MSG_STATUS_NOT_SAVED_CONTINUE = unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("PDP_BUTTON_NOT_SAVED_CONTINUE")), "\");\r\n            var PDP_projUid = \"", ProjectUid, "\";\r\n            var PDP_ret = \"", ReturnLocation, "\";\r\n            var PDP_projName = \"", ProjectName, "\";\r\n            var PDP_EPTName = unescape(\"", PJUtility.PJEscape(HttpUtility.HtmlEncode(eptName)), "\");\r\n            var PDP_proj_is_visibility = ", InVisibilityMode ? "true" : "false", ";\r\n            var PDP_proj_has_mpp_in_docLib = ", HasMppInDocLib ? "true" : "false", ";\r\n            var PDP_TaskList_Location = unescape(\"", PJUtility.PJEscape(stringLiteralToEscape), "\");\r\n            var PDP_SharePointPermissionMode = ", (PjContext.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint) ? "true" : "false", ";\r\n            var PDP_SEC_HasOpenProjectPermission = ", bUserHasOpenProjectPermission ? "true" : "false", ";\r\n\r\n            var PDP_NextStepRequiresCheckin = ", bNextStepRequiresCheckin ? "1" : "0", ";\r\n            var queue_constant_Job_ProjectCreate = ", 22, ";\r\n            var queue_constant_Job_ProjectCheckIn = ", 21, ";\r\n            var queue_constant_Job_ProjectUpdate = ", 28, ";\r\n            var queue_constant_Job_ProjectPublish = ", 24, ";\r\n\r\n            ", GetLocalizedStrings("PDP_BUTTON_ACTION_PROCESSING", "PDP_BUTTON_ACTION_CHECKIN", "PDP_BUTTON_ACTION_CHECKINGIN", "PDP_BUTTON_ACTION_NEXTSTEP", "PDP_BUTTON_ACTION_PUBLISH", "PDP_BUTTON_ACTION_SAVE", "PDP_BUTTON_ACTION_SAVING_CHECKINGIN", "PDP_BUTTON_NOT_SAVED", "PDP_BUTTON_SAVE_JOB_QUEUED", "PDP_BUTTON_SAVE_JOB_COMPLETED", "PDP_BUTTON_STATUS_WORKFLOW_ERROR", "PDP_BUTTON_STATUS_WORKFLOW_INITIATED", "PDP_BUTTON_STATUS_WORKFLOW_INPROGRESS", "PDP_BUTTON_WORKFLOW_MUST_SAVE", "PDP_CHANGE_EPT_DIALOG_TITLE", "PDP_CHECKIN_TIMEOUT_ERROR_MESSAGE", "PDP_CLOSE_DIALOG_STALE_SESSION_TITLE", "PDP_CLOSE_DIALOG_TITLE", "PDP_ERRORFIELDS_NO_SAVE", "PDP_FIELD_VALIDATION_FAILURE_HEADER", "PDP_NEXT_PREVIOUS_UNSAVED_CONFIRM_PROMPT", "PDP_NOTIFICATION_CREATING_EPT", "PDP_RESTART_WORKFLOW_DIALOG_TITLE", "PDP_SAVE_TIMEOUT_ERROR_MESSAGE", "PDP_STALE_SESSION_ERROR_MESSAGE", "PDP_STATUS_LAST_MODIFIED_FORMAT", "PDP_TIMEOUT_DIALOG_TITLE", "PDP_TIMEOUT_DIALOG_TITLE_STILL_CHECKING_IN", "PDP_TIMEOUT_DIALOG_TITLE_STILL_PROCESSING", "PDP_TIMEOUT_DIALOG_TITLE_STILL_SAVING", "WEBPARTS_PDPFEATURECTL_CANNOT_CHECK_IN", "WEBPARTS_PDPFEATURECTL_CANNOT_CHECK_OUT", "WEBPARTS_PDPFEATURECTRL_CANNOT_SUBMIT", "WEBPARTS_PROJECTFIELDPART_NO_PERMISSION_ALERT1", "WEBPARTS_PROJECTFIELDPART_NO_PERMISSION_ALERT2", "ADMIN_QUEUE_ERROR_DLG_DETAILS_TEXT", "QUEUE_STATUS_CHECKER_JOB_CANCELED_ALERT", "STATUSUPDATE_PROCESSING_READONLY", "STATUSUPDATE_PROCESSING_READWRITE", "STATUSUPDATE_SUBMITTED_READONLY", "STATUSUPDATE_SUBMITTED_READWRITE", "STATUSUPDATE_SUBMITTED_PROCESSING_READONLY", "STATUSUPDATE_SUBMITTED_PROCESSING_READWRITE", "PDP_BUTTON_ACTION_CANCELLING_RECOVERY_MODE", "PDP_BUTTON_ACTION_RELOAD_RECOVERY_MODE", "PDP_EDIT_SESSION_TIMEOUT", "PDP_VISIBILITY_WARNING", "PDP_MPP_IN_DOCLIB_WARNING"), "\r\n            var PDP_MSG_NO_STATUS_PAGE_AVAILABLE = \"The workflow status page cannot be located. Contact your administrator.\";\r\n\r\n            var currentPendingQueueWork = ", amountOfPendingQueueWork, ";\r\n            var projectLastSaveTime = \"", CurProjectLastSaveTime, "\";\r\n            var PDP_TIMEOUT_CREATE_HTML = unescape(\"", PJUtility.PJEscape(GetCreateTimeoutMessageAndHtml()), "\");\r\n            var PDP_TIMEOUT_SAVE_NOTIFY_HTML = unescape(\"", PJUtility.PJEscape(GetTimeoutNotificiationHtml()), "\");\r\n            var PDP_SESSION_GUID = \"", ProjectDetailPages.PDP_SESSION_GUID.ToString(), "\";\r\n\r\n            function UpdateProjectSaveInfo(context)\r\n            {\r\n               var arg = \"UPDATESESSIONINFO\";\r\n               ", Page.ClientScript.GetCallbackEventReference(this, "arg", "PDPSessionManagement.UpdateSaveInfoCallback", "context", useAsync: true), ";\r\n            }\r\n\r\n            function CancelEditingInRecoveryMode()\r\n            {\r\n                PDPInfrastructure.CancelEditingInRecoveryMode();\r\n                return;\r\n            }\r\n\r\n            PDPSessionManagement.Initialize(projectLastSaveTime, currentPendingQueueWork);\r\n\r\n            PDPButton.SetWritability = function(mode)\r\n            {\r\n               // If submit button has been clicked from the UI then we leave the button state alone.\r\n               if(g_SubmitWFClickedByUser)\r\n               {\r\n                  return;\r\n               }\r\n\r\n               PDPInfrastructure.SetEditButtonState(!state, true);\r\n               PDPInfrastructure.SetSaveButtonState((state && ", HasSavePermissions ? "true" : "false", "), true);\r\n               PDPInfrastructure.SetSubmitButtonState(state && ", bSeeSubmit ? "true" : "false", ", true); // TODO: need to also check whether Workflow group is hidden.\r\n\r\n               if (typeof(WPDPParts) == \"undefined\")\r\n               {\r\n                  return;\r\n               }\r\n\r\n               for (var i = 0; i < WPDPParts.length; i++)\r\n               {\r\n                  if(typeof(WPDPParts[i].EnablePart) == \"function\")\r\n                  {\r\n                     WPDPParts[i].EnablePart(mode);\r\n                  }\r\n                  WPDPParts[i].IsDirty = false; // clear the dirty Status that might occur\r\n               }\r\n            }\r\n\r\n            PDPButton.RaiseCallbackButtonEvent = function(arg,ctx)\r\n            {\r\n               ", Page.ClientScript.GetCallbackEventReference(this, "arg", "PDPButton.CallbackCompleted", "ctx", "PDPButton.CallbackError", useAsync: false), ";\r\n            }\r\n\r\n            PDPInfrastructure.RaiseCommandObjectCallbackEvent = function(eventCommand, cmdObject)\r\n            {\r\n               ", Page.ClientScript.GetCallbackEventReference(this, "eventCommand", "PDPInfrastructure.CmdObjectEventSuccessful", "cmdObject", "PDPInfrastructure.CmdObjectEventFailed", useAsync: false), ";\r\n            }\r\n            \r\n            function GetErrorMessage(errorID)\r\n            {\r\n               switch(errorID)\r\n               {\r\n                  case ", 135, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_CANNOT_ASSIGN_SUMMARY_TASK")), "\");\r\n                  case ", 1047, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_ACTUALS_PROTECTED_ERROR")), "\");\r\n                  case ", 2000, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_CORRELATION_BLOCKED_ERROR")), "\") + \" [\" + \"", PSErrorID.ResourceNotFound.ToString(), "\" + \"]\";\r\n                  case ", 2011, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_CORRELATION_BLOCKED_ERROR")), "\") + \" [\" + unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESUIDINVALID")), "\") + \"]\";\r\n                  case ", 7036, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_QSTATUSCHECKER_SAVE_MORE_FREQUENTLY_ALERT")), "\");\r\n                  case ", 1034, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_ALREADY_EXISTS_ERROR")), "\");\r\n                  case ", 11713, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJECT_CUSTOM_FIELDS_REQUIRED_ERROR")), "\");\r\n                  case ", 69, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PROJ_START_DATE_INVALID_ALERT")), "\");\r\n                  case ", 72, ":\r\n                  case ", 71, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_TASK_DURATION_NOT_VALID")), "\");\r\n                  case ", 11706, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_INVALID_LT_CF_VALUE")), "\");\r\n                  case ", 10102, ":\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_PLAN_CHECKED_IN")), "\");\r\n                  case -1:\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_UNKNOWN_NONSOAP_ERROR")), "\");\r\n                  default:\r\n                     return unescape(\"", PJUtility.PJEscape(PJUtility.GetLocalizedString("LIGHTWEIGHTPROJECTS_LWPDETAILS_CORRELATION_BLOCKED_ERROR")), "\");\r\n               }\r\n\r\n               return g_sEmptyString;\r\n            }\r\n           \r\n           PDPButton.CheckAndSavePDPDirty = function(afterSave)\r\n           {\r\n                if (PDPButton.IsPDPDirty()) {\r\n                   if (WCAlert(\"", PJUtility.GetLocalizedString("PDP_BUTTON_NOT_SAVED"), "\", ", 4, ") == ", 6, ") {\r\n                       PDPButton.SaveData(afterSave);\r\n                       return true;\r\n                   }\r\n                }\r\n                return false;\r\n           }\r\n           "));
			string text = PJUtility.FormatString("var pdpPwaSitePath = unescape('{0}');", PJUtility.PJEscape(PjContext.SitePath));
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "pdppwasite", text);
			CssRegistration.Register($"/{SPUtility.ContextLayoutsFolder}/styles/Themable/PWAStyle.css", true);
			ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("PDPLib.js"), false);
			ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWAResxFile(new string[1] { "Utility" }), false);
			ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("ps.projectmanagers.js"), false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetCreateTimeoutMessageAndHtml()
	{
		return PJUtility.FormatString(PJUtility.GetLocalizedString("PDP_CREATE_TIMEOUT_ERROR_MESSAGE"), HttpUtility.HtmlEncode(eptName));
	}

	private static string GetTimeoutNotificiationHtml()
	{
		string text = PJUtility.FormatString(PJUtility.GetLocalizedString("PDP_SAVE_TIMEOUT_NOTIFICATION_DETAILED_MESSAGE"), "<a href='#' onclick=\"PJ_NavigateWebPartPage('MyJobs.aspx', pdpPwaSitePath);\">", "</a>");
		return PJUtility.FormatString("<div onMouseOver=\"PDPInfrastructure.DisplayNotificationDiv(true,'saveTimeoutExtdInfo');\" onMouseOut=\"PDPInfrastructure.DisplayNotificationDiv(false,'saveTimeoutExtdInfo');\">{0}<div id=\"saveTimeoutExtdInfo\" Style=\"display: none\">{1}</div></div>", PJUtility.GetLocalizedString("PDP_SAVE_TIMEOUT_NOTIFICATION_MESSAGE"), text);
	}

	private string BuildSubmitPromptMessage()
	{
		string text = ((!string.IsNullOrEmpty(stageSubmitDescription)) ? stageSubmitDescription : PJUtility.FormatString(PJUtility.GetLocalizedString("PDP_SUMIT_TO_WORKFLOW_DEFAULT_PROMPT"), ProjectName));
		return PJUtility.FormatString(PJUtility.GetLocalizedString("PDP_SUMIT_TO_WORKFLOW_FULL_PROMPT"), text, "<br><br>");
	}

	private static string GetLocalizedStrings(params string[] resourceIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in resourceIds)
		{
			stringBuilder.Append(BuildEscapedStringVariable(text, PJUtility.GetLocalizedString(text)));
		}
		return stringBuilder.ToString();
	}

	private static string BuildEscapedStringVariable(string variableName, string variableValue)
	{
		if (!string.IsNullOrEmpty(variableValue))
		{
			variableValue = PJUtility.PJEscape(variableValue);
		}
		return PJUtility.FormatString("var {0} = unescape(\"{1}\");{2}", variableName, variableValue, Environment.NewLine);
	}

	internal static void CheckoutProjectForPDPEdit(PJContext pjContext, Guid projUid)
	{
		if (pjContext != null && projUid != Guid.Empty)
		{
			pjContext.PSI.PWAWebService.ProjectCheckOutProject(projUid, ProjectDetailPages.PDP_SESSION_GUID, "PWA PDP Edit");
		}
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		if (HtmlErrorDialog.DoesDialogHaveError(htmlErrorDialog))
		{
			if (typeof(CheckInErrorHtmlDialog) == htmlErrorDialog.GetType())
			{
				return ((CheckInErrorHtmlDialog)htmlErrorDialog).CheckinErrorHtmlDialogForCallback;
			}
			return htmlErrorDialog.HtmlDialogForCallback;
		}
		if (exc != null)
		{
			return "e" + exc.Message;
		}
		if (errors != null && errors.Length > 0)
		{
			if (errors[0].ErrId == PSErrorID.CICOCheckedOutInOtherSession)
			{
				return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTINOTHERSESSION");
			}
			if (errors[0].ErrId == PSErrorID.CICOCheckedOutToOtherUser)
			{
				return "r" + PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTTOOTHERUSER");
			}
			if (errors[0].ErrId != PSErrorID.CICOAlreadyCheckedOutInSameSession)
			{
				if (errors[0].ErrId == PSErrorID.ProjectIDInvalid || errors[0].ErrId == PSErrorID.GeneralSecurityAccessDenied)
				{
					return "e" + PJUtility.GetLocalizedString("PDP_ERROR_CANNOT_SAVE_MSG");
				}
				if (errors[0].ErrId == PSErrorID.CICONotCheckedOut)
				{
					return (bWarnOnly ? "w" : "e") + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTCHECKEDOUTTOUSER");
				}
				if (errors[0].ErrId == PSErrorID.ProjectHasWriteLock)
				{
					return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASWRITELOCK");
				}
				if (errors[0].ErrId == PSErrorID.GeneralQueueCorrelationBlocked)
				{
					return "e" + PJUtility.GetLocalizedString("PDP_ERROR_CORRELATION_BLOCKED");
				}
				if (errors[0].ErrId == PSErrorID.ProjectCannotUpdateDueToVisibilityMode)
				{
					return "e" + PJUtility.GetLocalizedString("PDP_ERROR_VISIBILITY_MODE");
				}
				if (errors[0].ErrId == PSErrorID.GeneralActionCanceledByEventHandler)
				{
					string text = string.Empty;
					if (errors[0].ErrorAttributes != null && errors[0].ErrorAttributes.Length > 0 && !string.IsNullOrEmpty(errors[0].ErrorAttributes[0]))
					{
						text = text + "<br /><br />" + errors[0].ErrorAttributes[0];
					}
					return "e" + PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR") + text;
				}
				if (errors[0].ErrId == PSErrorID.GeneralDalDatabaseIsReadOnly)
				{
					return "e" + PJUtility.GetLocalizedString("DATABASE_IS_READONLY_STATUS_MESSAGE");
				}
				if (errors[0].ErrId == PSErrorID.ProjectNotCheckedoutToUser)
				{
					return "s" + eventArg;
				}
				return "e" + errors[0].ErrId;
			}
		}
		if (eventArg == null)
		{
			eventArg = "s";
		}
		return "s" + eventArg + "|" + _returnMsg;
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		//IL_0029: Expected O, but got Unknown
		bWarnOnly = false;
		_returnMsg = string.Empty;
		eventArg = eventArgument;
		htmlErrorDialog = null;
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(19931588u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage((Exception)(object)ex2, "Canary token Validation failed in PDP Feature Control"));
			exc = (Exception)(object)ex2;
			return;
		}
		try
		{
			switch (eventArgument)
			{
			case "CHECKOUT":
			{
				CheckoutProjectForPDPEdit(PjContext, projUid);
				ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectEntities(projUid, 1, DataStoreEnum.WorkingStore);
				_returnMsg = BuildCheckOutResponse(projectDataSet);
				break;
			}
			case "CHECKIN":
				HandleCheckin();
				break;
			case "SAVE":
				PjContext.PSI.PWAWebService.ProjectUpdateLastPDPSaved(projUid, SPContext.Current.ListItem.UniqueId);
				break;
			case "CANCELCORRELATION":
				PjContext.PSI.QueueSystemWebService.CancelCorrelation(projUid, cancelSendIncompleteJobs: true);
				break;
			case "Publish":
			{
				Guid jobUid = PSUtility.NewSequentialUid();
				_returnMsg = jobUid.ToString();
				PjContext.PSI.PWAWebService.ProjectQueuePublish(jobUid, projUid, fullPublish: false, string.Empty);
				break;
			}
			case "NextStep":
				if (ValidatePDPData())
				{
					PjContext.PSI.WorkflowWebService.RunProjectWorkflow(projUid);
				}
				break;
			case "NextStepCheck":
			{
				_returnMsg = string.Empty;
				WorkflowDataSet workflowDataSet = PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projUid, readAllStagesAndPhases: false);
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				Guid guid = Guid.Empty;
				string text = string.Empty;
				foreach (WorkflowDataSet.WorkflowStatusRow item in workflowDataSet.WorkflowStatus)
				{
					switch ((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS)
					{
					case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.CompletedWithErrors:
						flag2 = true;
						text = (item.IsSTAGE_INFONull() ? string.Empty : item.STAGE_INFO);
						goto end_IL_0337;
					case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WorkflowCompleted:
						flag = true;
						goto end_IL_0337;
					case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WaitingForApproval:
						flag4 = (bWaitForExternalApproval = true);
						goto end_IL_0337;
					case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WorkflowProcessing:
						flag5 = true;
						goto end_IL_0337;
					case Microsoft.Office.Project.Server.Library.Workflow.StageStatus.WaitingForInput:
						if ((item.IsSUBMITTED_DATENull() ? DateTime.MinValue : item.SUBMITTED_DATE).CompareTo(item.WORKFLOW_MOD_DATE) < 0)
						{
							guid = item.STAGE_UID;
							flag3 = true;
							text = (item.IsSTAGE_INFONull() ? string.Empty : item.STAGE_INFO);
						}
						else
						{
							flag5 = true;
						}
						goto end_IL_0337;
					}
					continue;
					end_IL_0337:
					break;
				}
				if (!flag2 && !flag && flag5)
				{
					break;
				}
				try
				{
					ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectEntities(projUid, 1, DataStoreEnum.WorkingStore);
					if (projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
					{
						PjContext.PSI.PWAWebService.ProjectCheckOutProject(projUid, ProjectDetailPages.PDP_SESSION_GUID, "PWA PDP Edit");
					}
				}
				catch (SoapException e)
				{
					errors = new PSClientError(e).GetAllErrors();
					if (errors[0].ErrId != PSErrorID.CICOAlreadyCheckedOutInSameSession)
					{
						throw;
					}
					errors = null;
				}
				if (flag)
				{
					_returnMsg = "g";
				}
				else if (flag2)
				{
					_returnMsg = "h" + PJUtility.FormatString(PJUtility.GetLocalizedString("PDP_BUTTON_STATUS_WORKFLOW_ERROR_MSG"), text);
				}
				else if (flag4)
				{
					_returnMsg = "a";
				}
				else if (flag3)
				{
					if (!guid.Equals(Guid.Empty) && currentStageUid != guid)
					{
						_returnMsg = "d";
					}
					else
					{
						_returnMsg = "i" + text;
					}
				}
				break;
			}
			case "UPDATESESSIONINFO":
				_returnMsg = UpdateSessionInformation();
				break;
			}
		}
		catch (SoapException e2)
		{
			errors = new PSClientError(e2).GetAllErrors();
		}
		catch (Exception ex3)
		{
			exc = ex3;
		}
	}

	private static string BuildCheckOutResponse(ProjectDataSet dsProject)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (dsProject.Project[0].IsPROJ_LAST_SAVEDNull())
		{
			stringBuilder.Append("0");
		}
		else
		{
			stringBuilder.Append(dsProject.Project[0].PROJ_LAST_SAVED.Ticks.ToString(CultureInfo.InvariantCulture));
		}
		stringBuilder.Append("|");
		if (!dsProject.Project[0].IsPROJ_CHECKOUTDATENull())
		{
			stringBuilder.Append(dsProject.Project[0].PROJ_CHECKOUTDATE);
		}
		stringBuilder.Append("|");
		if (!dsProject.Project[0].IsPROJ_LAST_SAVEDNull())
		{
			stringBuilder.Append(dsProject.Project[0].PROJ_LAST_SAVED);
		}
		return stringBuilder.ToString();
	}

	private bool ValidatePDPData()
	{
		htmlErrorDialog = ValidateRequiredProjectSummaryData(ProjectSummaryDataValidationLevel.ValidateAllRequiredProjectSummaryData);
		return !HtmlErrorDialog.DoesDialogHaveError(htmlErrorDialog);
	}

	private bool HandleCheckin()
	{
		if (!ValidateProjectForCheckIn())
		{
			return false;
		}
		ProjectDataSet projectDataSet = PjContext.PSI.PWAWebService.ProjectReadProjectEntities(projUid, 1, DataStoreEnum.WorkingStore);
		bool flag = false;
		if (!projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
		{
			if (!(projectDataSet.Project[0].PROJ_CHECKOUTBY == PjContext.UserGuid) || !(projectDataSet.Project[0].PROJ_SESSION_UID == ProjectDetailPages.PDP_SESSION_GUID))
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			errors = new PSErrorInfo[1];
			errors[0] = new PSErrorInfo(PSErrorID.ProjectNotCheckedoutToUser, Guid.Empty, string.Empty, null, null);
			bWarnOnly = true;
			return false;
		}
		PjContext.PSI.PWAWebService.ProjectQueueCheckInProject(PSUtility.NewSequentialUid(), projUid, force: false, ProjectDetailPages.PDP_SESSION_GUID, "PWA PDP Edit");
		return true;
	}

	private bool ValidateProjectForCheckIn()
	{
		if (WorkflowDefinedForProject())
		{
			return true;
		}
		htmlErrorDialog = ValidateRequiredProjectSummaryData(ProjectSummaryDataValidationLevel.ValidateRequiredProjectCustomFields);
		return !HtmlErrorDialog.DoesDialogHaveError(htmlErrorDialog);
	}

	private bool WorkflowDefinedForProject()
	{
		if (Guid.Empty == projUid)
		{
			return false;
		}
		WorkflowDataSet workflowDataSet = PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projUid, readAllStagesAndPhases: true);
		if (workflowDataSet.WorkflowInstance.Count < 1 || workflowDataSet.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
		{
			return false;
		}
		return true;
	}

	private HtmlErrorDialog ValidateRequiredProjectSummaryData(ProjectSummaryDataValidationLevel valLevel)
	{
		DataSet validationResults = PjContext.PSI.PWAWebService.ProjectValidateRequiredProjectSummaryData(projUid, (int)valLevel);
		IValidationResults instance = ValidationResults.GetInstance(validationResults, PjContext, ProjectUid);
		return CheckInErrorHtmlDialog.GetInstance(instance, ProjectUid);
	}
}
