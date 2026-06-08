using System;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class OpenWorkbookOperation : UserOperation
{
	private string m_originalUri;

	private Uri m_url;

	private bool m_openItemPermission;

	private bool m_hasPermissionToSaveFile;

	private bool m_viewOnly;

	private string m_workbookId;

	private bool m_supportsEditing;

	private string m_copyAndEditUri;

	private string m_fileSharingUri;

	private string m_filePropertiesUri;

	private string m_closeUri;

	private string m_hostViewUri;

	private int m_fileSourceId;

	internal Uri Url => m_url;

	internal bool OpenItemPermission
	{
		get
		{
			return m_openItemPermission;
		}
		set
		{
			m_openItemPermission = value;
		}
	}

	internal bool HasPermissionsToSaveFile
	{
		get
		{
			return m_hasPermissionToSaveFile;
		}
		set
		{
			m_hasPermissionToSaveFile = value;
		}
	}

	internal bool SupportsEditing => m_supportsEditing;

	internal bool ViewOnly
	{
		get
		{
			return m_viewOnly;
		}
		set
		{
			m_viewOnly = value;
		}
	}

	internal string WorkbookId => m_workbookId;

	internal string CopyAndEditUri => m_copyAndEditUri;

	internal string FileSharingUri => m_fileSharingUri;

	internal string FilePropertiesUri => m_filePropertiesUri;

	internal string CloseUri => m_closeUri;

	internal string HostViewUri => m_hostViewUri;

	internal int FileSourceId => m_fileSourceId;

	internal override bool NeedWorkbookUntrimmed => false;

	internal OpenWorkbookOperation(OpenWorkbookInParameters inParameters)
	{
		m_originalUri = inParameters.Url;
		m_url = new Uri(m_originalUri);
		m_supportsEditing = false;
		m_copyAndEditUri = null;
		m_fileSharingUri = null;
		m_filePropertiesUri = null;
		m_closeUri = null;
		m_hostViewUri = null;
		m_fileSourceId = -1;
	}

	internal override void OnSessionReady()
	{
		PrepareWorkbookId();
	}

	internal override void OnUserPrincipalReady()
	{
		base.ExcelServiceBase.OpenWorkbookUrl = m_url;
	}

	protected override void StartExecution()
	{
		Request request = base.ExcelServiceBase.Request;
		Session session = request.Session;
		OpenItemPermission = false;
		ViewOnly = true;
		base.CommandParameter = base.ExcelServiceBase.Request.CommandParameter;
		base.CommandParameter.WorkbookId = m_workbookId;
		session.InitializeForManagedServicesOnly(Url);
		Finish();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}

	private void PrepareWorkbookId()
	{
		string workbookId;
		if (!SessionSite.IsEditMode)
		{
			workbookId = SessionSite.SessionId.ToString();
		}
		else
		{
			ExcelServerRegionalSettings excelServerRegionalSettings = SessionSite.SessionId.RegionalSettings.Clone();
			string name = ExcelServerRegionalSettings.CurrentUICulture.Name;
			CultureLogState logState = excelServerRegionalSettings.UnsafeSetUiCulture(name);
			base.ExcelServiceBase.AppendCultureLogMessageItems(logState);
			SessionId sessionId = new EditSessionId(ApplicationHost.SessionHost.StringRepresentationOfUrlToSendDown(m_url));
			sessionId.CollaborationUserId = base.ExcelServiceBase.CollaborationUserId;
			sessionId.RegionalSettings = excelServerRegionalSettings;
			sessionId.SubscriberId = SessionSite.SessionId.SubscriberId;
			workbookId = sessionId.ToString();
		}
		m_workbookId = workbookId;
	}
}
