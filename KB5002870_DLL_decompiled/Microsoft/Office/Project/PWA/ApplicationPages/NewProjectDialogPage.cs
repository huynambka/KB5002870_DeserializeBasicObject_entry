using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class NewProjectDialogPage : PJWebPage, ICallbackEventHandler
{
	private enum QueueResultCode
	{
		Incomplete,
		Success,
		Failed
	}

	private string _projectName;

	private Guid _projectUid;

	private string _callbackResult;

	private string _projectSitePath;

	private string _eptUid;

	private string _projectCreatedLocation;

	protected string _eptInfos;

	private PSClientError _errors;

	private QueueResultCode _queueCode;

	protected Label idSiteLocation;

	protected HtmlInputHidden idEptUid;

	protected HtmlInputHidden idProjectCreatedLocation;

	protected HtmlInputHidden idSiteReadOnly;

	protected HtmlInputHidden idEptInfos;

	protected HtmlGenericControl divLinks;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWA;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.NewProjectDialog;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.NewQuickProject;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsCallback)
		{
			RegisterCallbackHandler();
			ReadWssSettings();
		}
		IntializeControls();
	}

	private void ReadWssSettings()
	{
		base.PjContext.TryPSITag(1415199u, new StackFrame(0, fNeedFileInfo: true), delegate
		{
			if (!string.IsNullOrEmpty(GetQS("EntProjectTypeUID")))
			{
				Guid eptUid = new Guid(GetQS("EntProjectTypeUID"));
				_projectSitePath = base.PjContext.PSI.PWAWebService.WorkflowReadProjectSiteLocation(eptUid);
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			_errors = errors;
		}, () => true);
	}

	private void IntializeControls()
	{
		if (!((Control)(object)this).Page.IsCallback)
		{
			PageTitle = PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_TITLE");
			_eptUid = GetQS("EntProjectTypeUID");
			idEptUid.Value = _eptUid;
			_projectCreatedLocation = GetQS("NewProjectCreatedLocation");
			idProjectCreatedLocation.Value = _projectCreatedLocation;
			if (_projectCreatedLocation.Equals("GettingStarted"))
			{
				PJUtility.SendAnalyticsTag(4268230u, ULSTraceLevel.Verbose, "Clicked GettingStarted's Create Project tile. Arrived NewProjectDialog.aspx");
			}
			idSiteReadOnly.Value = ((base.PjContext != null && base.PjContext.IsReadOnly) ? "1" : "0");
			idEptInfos.Value = null;
		}
		idSiteLocation.Text = _projectSitePath;
		if (!string.IsNullOrWhiteSpace(_eptUid))
		{
			divLinks.Visible = false;
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[3] { "Utility", "RibbonPage", "NewProjectDialog" }), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("NewProjectDialog.js"), false);
		JsApiManager.RegisterJsApiScript(((Control)(object)this).Page, ((Control)(object)this).Context);
	}

	public override void RaiseCallbackEvent(string eventArgument)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			_callbackResult = BuildErrorMessage(((Exception)(object)ex2).Message, bFatal: true);
			return;
		}
		XDocument xDocument = XDocument.Parse(eventArgument);
		XElement xElement = xDocument.Element("CREATEPROJECT");
		if (xElement != null)
		{
			_projectName = xElement.Value;
			idEptUid.Value = xElement.Attribute("eptUid").Value;
			CreateProject();
			return;
		}
		xElement = xDocument.Element("CHECKPUBLISH");
		if (xElement != null)
		{
			CheckPublishComplete(xElement.Value);
			return;
		}
		xElement = xDocument.Element("CHECKWORKFLOW");
		if (xElement != null)
		{
			CheckStartWorkflowComplete(xElement.Value);
		}
		xElement = xDocument.Element("CHECKPROJECTSITE");
		if (xElement != null)
		{
			CheckProjectSiteComplete(xElement.Value);
		}
	}

	public override string GetCallbackResult()
	{
		if (_errors != null)
		{
			PSErrorInfo[] allErrors = _errors.GetAllErrors();
			return ParseError(allErrors[0], null, isDefaultFatal: false);
		}
		return _callbackResult;
	}

	private void CheckProjectSiteComplete(string projectUid)
	{
		QueueConstants.QueueMsgType[] queueMsg = new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.CreateWssSite };
		_queueCode = CheckQueue(projectUid, queueMsg, out var errorString);
		if (_queueCode == QueueResultCode.Failed)
		{
			_callbackResult = BuildQueueErrorMessage(errorString, PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_FATAL_ERROR_CREATE_SITE", "<a href='javascript:ServerCallback:ServerCallback.RedirectProjectCenter()'>", "</a>"), isFatal: true);
		}
		else
		{
			_callbackResult = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (int)_queueCode });
		}
	}

	private void CheckPublishComplete(string projectUid)
	{
		QueueConstants.QueueMsgType[] queueMsg = new QueueConstants.QueueMsgType[2]
		{
			QueueConstants.QueueMsgType.ProjectCreate,
			QueueConstants.QueueMsgType.ProjectPublish
		};
		_queueCode = CheckQueue(projectUid, queueMsg, out var errorString);
		if (_queueCode == QueueResultCode.Failed)
		{
			_callbackResult = BuildQueueErrorMessage(errorString, PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_FATAL_ERROR_CREATE_OR_PUBLISH"), isFatal: true);
			return;
		}
		_callbackResult = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (int)_queueCode });
	}

	private void CheckStartWorkflowComplete(string projectUid)
	{
		QueueConstants.QueueMsgType[] queueMsg = new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.WorkflowStartWorkflow };
		_queueCode = CheckQueue(projectUid, queueMsg, out var errorString);
		if (_queueCode == QueueResultCode.Failed)
		{
			_callbackResult = BuildQueueErrorMessage(errorString, PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_FATAL_ERROR_CREATE_OR_PUBLISH"), isFatal: true);
			return;
		}
		_callbackResult = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (int)_queueCode });
	}

	private QueueResultCode CheckQueue(string projectUid, QueueConstants.QueueMsgType[] queueMsg, out string errorString)
	{
		errorString = string.Empty;
		DateTime tomorrow = DateTime.UtcNow + new TimeSpan(2, 0, 0, 0);
		DateTime lastWeek = DateTime.UtcNow - new TimeSpan(2, 0, 0, 0);
		QueueStatusDataSet queueData = new QueueStatusDataSet();
		base.PjContext.TryPSITag(1415200u, new StackFrame(0, fNeedFileInfo: true), delegate
		{
			queueData = base.PjContext.PSI.QueueSystemWebService.ReadProjectJobStatus(new Guid[1]
			{
				new Guid(projectUid)
			}, queueMsg, null, lastWeek, tomorrow, -1, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
		}, delegate(PSI psi, PSClientError errors)
		{
			_errors = errors;
		}, () => true);
		if (queueData.Tables.Count == 0 || queueData.Tables[0].Rows.Count == 0)
		{
			return QueueResultCode.Incomplete;
		}
		foreach (QueueStatusDataSet.StatusRow row in queueData.Tables[0].Rows)
		{
			switch ((QueueConstants.JobState)row.JobCompletionState)
			{
			case QueueConstants.JobState.Failed:
			case QueueConstants.JobState.FailedNotBlocking:
			case QueueConstants.JobState.CorrelationBlocked:
			case QueueConstants.JobState.Canceled:
				base.PjContext.PSI.QueueSystemWebService.GetJobCompletionState(row.JobGUID, out errorString);
				return QueueResultCode.Failed;
			default:
				return QueueResultCode.Incomplete;
			case QueueConstants.JobState.Success:
				break;
			}
		}
		return QueueResultCode.Success;
	}

	private void CreateProject()
	{
		if (!Guid.TryParse(idEptUid.Value, out var eptUid))
		{
			eptUid = Guid.Empty;
		}
		ProjectDataSet dsProject = CreateProjectDataSet(eptUid);
		bool rethrow = false;
		base.PjContext.TryPSITag(1415201u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			CreateQueuedProject(dsProject, eptUid, psi);
		}, delegate(PSI psi, PSClientError errors)
		{
			_errors = errors;
		}, () => rethrow);
	}

	private void CreateQueuedProject(ProjectDataSet dsProject, Guid eptUid, PSI psi)
	{
		bool validateOnly = false;
		bool publishProject = true;
		Guid guid = PSUtility.NewSequentialUid();
		string value = idProjectCreatedLocation.Value;
		string empty = string.Empty;
		empty = ((eptUid != Guid.Empty) ? "ProjectCenterRibbonNewSharePointTasklist" : (value.Equals("projCenterNewProjectLink", StringComparison.OrdinalIgnoreCase) ? "AddAProjectLinkInProjectCenter" : ((!value.Equals("GettingStarted", StringComparison.OrdinalIgnoreCase)) ? "PWAHomePageCreateOrImportProject" : "GettingStartedCreateProjectTile")));
		bool flag = IsEptManaged(psi, eptUid);
		ProjectUsageLogging.ProjectUsageLogTag(6051662u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, empty, dsProject.Project[0].PROJ_UID, "JobUID", guid, "EptUID", eptUid, "IsManaged", flag);
		psi.PWAWebService.ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(guid, ProjectDetailPages.PDP_SESSION_GUID, "Quick Project Create", dsProject, validateOnly, publishProject);
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6051663u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, empty);
		if (flag)
		{
			_callbackResult = string.Format(CultureInfo.InvariantCulture, "<CREATIONSTATUS ProjectUid=\"{0}\" IsManaged=\"1\"/>", new object[1] { _projectUid });
		}
		else
		{
			CheckInProject(psi);
			_callbackResult = string.Format(CultureInfo.InvariantCulture, "<CREATIONSTATUS ProjectUid=\"{0}\" IsManaged=\"0\"/>", new object[1] { _projectUid });
		}
	}

	private void CheckInProject(PSI psi)
	{
		Guid jobUid = PSUtility.NewSequentialUid();
		bool flag = PJContext.Current.Security.AccessCheckProject(PSSecurityCategoryPermission.OpenProject, _projectUid);
		bool flag2 = PJContext.Current.Security.AccessCheckProjectAnyOf(new Guid[2]
		{
			PSSecurityCategoryPermission.SaveProject,
			PSSecurityCategoryPermission.EditProjectProperties
		}, _projectUid);
		if (flag && flag2)
		{
			psi.PWAWebService.ProjectQueueCheckInProject(jobUid, _projectUid, force: true, ProjectDetailPages.PDP_SESSION_GUID, "Quick Project Checkin");
		}
	}

	private ProjectDataSet CreateProjectDataSet(Guid eptUid)
	{
		ProjectDataSet projectDataSet = new ProjectDataSet();
		ProjectDataSet.ProjectRow projectRow = projectDataSet.Project.NewProjectRow();
		projectRow.PROJ_UID = (_projectUid = PSUtility.NewSequentialUid());
		projectRow.PROJ_NAME = _projectName.Trim();
		projectRow.PROJ_INFO_START_DATE = DateTime.UtcNow.Date;
		projectRow.ProjectOwnerID = base.PjContext.UserGuid;
		if (eptUid != Guid.Empty)
		{
			projectRow.ENTERPRISE_PROJECT_TYPE_UID = eptUid;
		}
		string serverCurrency = PJContext.Current.ServerCurrency;
		TextConverter textConverter = new TextConverter(base.PjContext);
		textConverter.SetCurrency(serverCurrency);
		projectRow.PROJ_OPT_CURRENCY_CODE = serverCurrency;
		projectRow.PROJ_OPT_CURRENCY_SYMBOL = textConverter.NumberFormat.CurrencySymbol;
		projectRow.PROJ_OPT_CURRENCY_DIGITS = textConverter.NumberFormat.CurrencyDecimalDigits;
		projectRow.PROJ_OPT_CURRENCY_POSITION = textConverter.NumberFormat.CurrencyPositivePattern;
		projectDataSet.Project.AddProjectRow(projectRow);
		return projectDataSet;
	}

	private bool IsEptManaged(PSI psi, Guid eptUid)
	{
		ULS.SendTraceTag(2229184u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Determining if the EPT is managed...");
		if (eptUid == Guid.Empty)
		{
			ULS.SendTraceTag(2229185u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "EPT not passed in, reading the default...");
			WorkflowDataSet workflowDataSet = psi.WorkflowWebService.ReadAvailableEnterpriseProjectTypes();
			foreach (WorkflowDataSet.EnterpriseProjectTypeRow item in workflowDataSet.EnterpriseProjectType)
			{
				if (item.IS_DEFAULT_PROJECT_TYPE)
				{
					ULS.SendTraceTag(2229186u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Found default EPT, it's managed = {0}", item.IS_MANAGED_PROJECT);
					return item.IS_MANAGED_PROJECT;
				}
			}
			ULS.SendTraceTag(2229187u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Didn't find the default EPT, assuming visibility mode....");
			return false;
		}
		ULS.SendTraceTag(2229188u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Reading EPT information eptUid = {0:D}", eptUid);
		WorkflowDataSet workflowDataSet2 = psi.WorkflowWebService.ReadEnterpriseProjectType(eptUid);
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = workflowDataSet2.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(eptUid);
		if (enterpriseProjectTypeRow2 != null)
		{
			ULS.SendTraceTag(2229189u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Found EPT = {0:D}, it's managed = {1}", eptUid, enterpriseProjectTypeRow2.IS_MANAGED_PROJECT);
			return enterpriseProjectTypeRow2.IS_MANAGED_PROJECT;
		}
		ULS.SendTraceTag(2229190u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Didn't find EPT = {0:D}, assuming visibility mode....");
		return false;
	}

	private string BuildQueueErrorMessage(string errorMessage, string defaultMessage, bool isFatal)
	{
		if (!string.IsNullOrEmpty(errorMessage))
		{
			PSClientError pSClientError = new PSClientError(errorMessage);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			if (allErrors.Length > 0)
			{
				return ParseError(allErrors[0], defaultMessage, isFatal);
			}
		}
		return BuildErrorMessage(defaultMessage, isFatal);
	}

	private string BuildErrorMessage(string message, bool bFatal)
	{
		XElement xElement = new XElement("error");
		xElement.SetAttributeValue("fatal", bFatal ? 1 : 0);
		xElement.Value = message;
		XDocument xDocument = new XDocument(xElement);
		return xDocument.ToString(SaveOptions.DisableFormatting);
	}

	private string ParseError(PSErrorInfo errorInfo, string defaultMessage, bool isDefaultFatal)
	{
		switch (errorInfo.ErrId)
		{
		case PSErrorID.GeneralSecurityAccessDenied:
			return BuildErrorMessage(PJUtility.GetLocalizedString("PDP_ERROR_CANNOT_SAVE_MSG"), bFatal: true);
		case PSErrorID.GeneralDalDatabaseIsReadOnly:
			return BuildErrorMessage(PJUtility.GetLocalizedString("DATABASE_IS_READONLY_STATUS_MESSAGE"), bFatal: true);
		case PSErrorID.ProjectInvalidOwner:
			return BuildErrorMessage(PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_OWNER"), bFatal: true);
		case PSErrorID.ProjectNameAlreadyExists:
			return BuildErrorMessage(PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEALREADYEXISTS"), bFatal: false);
		case PSErrorID.ProjectNameInvalid:
			return BuildErrorMessage(PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEINVALID"), bFatal: false);
		case PSErrorID.ProjectNameMissing:
			return BuildErrorMessage(PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEMISSING"), bFatal: false);
		case PSErrorID.ProjectNameTooLong:
			return BuildErrorMessage(PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMETOOLONG"), bFatal: false);
		case PSErrorID.GeneralActionCanceledByEventHandler:
			if (errorInfo.ErrorAttributes != null && errorInfo.ErrorAttributes.Length > 0 && !string.IsNullOrEmpty(errorInfo.ErrorAttributes[0]))
			{
				return BuildErrorMessage(errorInfo.ErrorAttributes[0], bFatal: false);
			}
			return BuildErrorMessage(PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR"), bFatal: false);
		default:
			if (string.IsNullOrWhiteSpace(defaultMessage))
			{
				return BuildErrorMessage(errorInfo.ErrId.ToString(), bFatal: false);
			}
			return BuildErrorMessage(defaultMessage, isDefaultFatal);
		}
	}

	private void RegisterCallbackHandler()
	{
		string text = "CallCreateProject";
		string localizedString = PJUtility.GetLocalizedString("NEW_PROJECT_DIALOG_QUEUE_TIMEOUT", "<a href='javascript:ServerCallback:ServerCallback.RedirectProjectCenter()'>", "</a>");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\nvar queueTimeoutMessage = unescape(\"" + PJUtility.PJEscape(localizedString) + "\");\r\n\r\nvar ServerCall = {};\r\nServerCall.CreateProject = function (args, context)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ServerCallback.OnCreateProjectSuccess", "context", useAsync: true) + "}\r\n\r\nServerCall.CheckPublishProject = function (args, context)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ServerCallback.OnCheckPublishProjectComplete", "context", useAsync: true) + "}\r\n\r\nServerCall.CheckStartWorkflow = function (args, context)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ServerCallback.OnCheckStartWorkflowComplete", "context", useAsync: true) + "}\r\n\r\nServerCall.CheckProjectSite = function (args, context)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ServerCallback.OnCheckProjectSiteComplete", "context", useAsync: true) + "}\r\n\r\n");
	}
}
